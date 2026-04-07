using SqlSugar;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using TKDataManager.model;
using TKDataManager.util;
using TKDataManager.util;
namespace TKDataManager.sql
{
    /// <summary>
    /// 检测结果存储帮助类
    /// 实现对检测结果的增删改查
    /// </summary>
    class SqlHelper
    {
        static SqlHelper instance;
        //一页的最大行数
        public static int pageRows = 20;

        static DB db = null;

        
        public void clearData() {
            db.Db.DbMaintenance.TruncateTable<UploadModel>();
            db.Db.DbMaintenance.TruncateTable<UploadModel.PatientModel>();
            db.Db.DbMaintenance.TruncateTable<UploadModel.ProjectModel>();
            db.Db.DbMaintenance.TruncateTable<UploadModel.Point>();
        }
        private SqlHelper()
        {
            db = new DB(DbType.Sqlite, @"DataSource=" + ToolUtils.GetCurrentProjectPath + @"\Database\test_result.kl");
        }

        public static SqlHelper getInstance()
        {
            if (instance == null)
            {
                instance = new SqlHelper();
            }
            return instance;
        }


        public List<UploadModel> queryAllUploadModel(Expression<Func<UploadModel,bool>> expression )
        {
            return queryAllUploadModel(expression, 1);
        }
        /**
        * 
        * 查询所有的UploadModel的数量
        * 
        **/
        public int queryCountUploadModle(Expression<Func<UploadModel, bool>> expression)
        {
            int count = db.Db.Queryable<UploadModel>()
             .Mapper((it) => it.project, (it) => it.projectId)
             .Mapper((it) => it.patient, (it) => it.patientId)
             .Where(expression).Count();
            return count;
        }
        /**
         * 
         * 根据分页号查询当页的UploadModel 不含point
         * 
         **/
        public List<UploadModel> queryAllUploadModel(Expression<Func<UploadModel, bool>> expression, int currentPage)
        {
            List<UploadModel> ums ;
            if (currentPage < 0)
            {//currentPage < 0 不分页，查找所有结果
              ums = db.Db.Queryable<UploadModel>()
             .Mapper((it) => it.project, (it) => it.projectId)
             .Mapper((it) => it.patient, (it) => it.patientId)
            // .OrderBy((um) => long.Parse(um.detectionNum), OrderByType.Desc)
             .OrderBy((um) => long.Parse(um.createTime), OrderByType.Desc)
             .Where(expression)
             .ToList();
            }
            else
            { //currentPage >=0 分页，查找对应结果
                ums = db.Db.Queryable<UploadModel>()
                .Mapper((it) => it.project, (it) => it.projectId)
                .Mapper((it) => it.patient, (it) => it.patientId)
                //  .OrderBy((um) => long.Parse(um.detectionNum), OrderByType.Desc)
                .OrderBy((um) => long.Parse(um.createTime), OrderByType.Desc)
                .Where(expression)
                .ToPageList(currentPage, pageRows);
            }
            return ums;
        }
        /// <summary>
        /// 获取数据
        /// </summary>
        /// <returns></returns>
        public List<UploadModel> queryModelByWhere(Expression<Func<UploadModel,bool>> whereUm) {
             List < UploadModel > ums = db.Db.Queryable<UploadModel>()
               .Mapper((it) => it.project, (it) => it.projectId)
               .Mapper((it) => it.patient, (it) => it.patientId)
               .Where(whereUm)
               //  .OrderBy((um) => long.Parse(um.detectionNum), OrderByType.Desc)
               .OrderBy((um) => long.Parse(um.createTime), OrderByType.Desc)
               .ToList();
            return ums;
        }
        /**
         * 
         * 根据条码查询UploadModel 不含point
         * 
         **/
        public List<UploadModel> queryAllUploadModelForBarCode(String barCode)
        {

            List<UploadModel> ums = db.Db.Queryable<UploadModel, UploadModel.PatientModel, UploadModel.ProjectModel>
                ((um, pm, pm2) => new object[] {
                    JoinType.Left,um.patientId==pm.id,JoinType.Left,um.projectId==pm2.id
                })
                .Where((um, pm) => pm.patientNum == barCode)
                .Mapper((it) => it.patient, (it) => it.patientId)
                .Mapper((it) => it.project, (it) => it.projectId)
                .ToList();


            return ums;
        }
        /**
         * 
         * 根据条码查询patient 
         * 
         **/
        public List<UploadModel.PatientModel> queryPatientForBarCode(String barCode)
        {
            List<UploadModel.PatientModel> ums = db.Db.Queryable<UploadModel.PatientModel>()
               .WhereIF(!string.IsNullOrEmpty(barCode), it => it.patientNum == barCode)
               .ToList();
            return ums;
        }
       /**
       * 
       * 根据UploadModel的 pointid查询包含point的完整的UploadModel对象
       * 
       **/
        public UploadModel queryUploadModelPoint(UploadModel upload)
        {
            if (upload == null) return null;
            if (upload.pointsId <= 0) return upload;
            UploadModel.Point p = db.Db.Queryable<UploadModel.Point>()
                    .InSingle(upload.pointsId);
            upload.point = p;
            upload.points = p.point;
            return upload;
        }
        //根据仪器id获取lastid
        public int GetMachineId(string machineId)
        {
            MachineId m = db.Db.Queryable<MachineId>()
                .Where(s => s.machineId == machineId).First();
            if (m == null)
            {
                return 0;
            }
            else
            {
                return m.lastId;
            }
        }
        //根据仪器id更新lastid
        public int SetMachineId(string machineId, int lastId)
        {
            Log.info($"SetMachineId machineId={machineId} lastId={lastId}");
            MachineId m = db.Db.Queryable<MachineId>()
              .Where(s => s.machineId == machineId).First();

            if (m != null)
            {
                m.lastId = lastId;
                int count = db.Db.Updateable(m).ExecuteCommand(); return count;
            }
            else
            {
                m = new MachineId(machineId, lastId);
                int count = db.Db.Insertable(m).ExecuteCommand(); return count;
            }

        }

        public Task<int> AddAsync(UploadModel.ProjectModel model)
        {
            return db.Db.Insertable(model).ExecuteReturnIdentityAsync();
        }
        public Task<int> AddAsync(UploadModel.PatientModel model)
        {
            return db.Db.Insertable(model).ExecuteReturnIdentityAsync();
        }
        public Task<int> AddAsync(UploadModel.Point model)
        {
            return db.Db.Insertable(model).ExecuteReturnIdentityAsync();
        }
        public Task<int> AddAsync(UploadModel model)
        {
            return db.Db.Insertable(model).ExecuteReturnIdentityAsync();
        }

        public int Add(UploadModel.ProjectModel model)
        {
            return db.Db.Insertable(model).ExecuteReturnIdentity();
        }
        public int Add(UploadModel.PatientModel model)
        {
            return db.Db.Insertable(model).ExecuteReturnIdentity();
        }
        public int Add(UploadModel.Point model)
        {
            return db.Db.Insertable(model).ExecuteReturnIdentity();
        }
        public int Add(UploadModel model)
        {
            return db.Db.Insertable(model).ExecuteReturnIdentity();
        }

        public void Update(UploadModel model)
        {
            int count = db.Db.Updateable(model).ExecuteCommand();
            Log.info("Update UploadModel count=" + count);
        }

        public void Update(UploadModel.PatientModel model)
        {
            int count = db.Db.Updateable(model).ExecuteCommand();
            Log.info("Update PatientModel count=" + count);
        }
        /// <summary>
        /// 
        /// 更新结果记录，除了患者信息不更新。用于结果上传后的匹配已录入的患者信息
        /// 
        /// </summary>
        /// <param name="model"></param>
        public int UpdateUploadModelExceptPatientInfo(UploadModel model)
        {
            int row = db.Db.Updateable(model).ExecuteCommand();
            return row;
        }

        public UploadModel GetUploadModel(Expression<Func<UploadModel, bool>> func)
        {
            UploadModel um = db.Db.Queryable<UploadModel>()
           .Mapper((it) => it.project, (it) => it.projectId)
           .Mapper((it) => it.patient, (it) => it.patientId)
           //.Where((it) => it.patient.patientNum == "")
           .Where(func)
           .OrderBy((it) => it.createTime, OrderByType.Desc)
           .First();
            return um;
        }
        ///// <summary>
        ///// 获取第一个需要覆盖的数据
        ///// 规则
        ///// 1、以登记时间顺序排序，第一个没有检测结果，并且没有跳过的数据
        ///// </summary>
        ///// <returns></returns>
        //public UploadModel GetNeedCoverUploadModel()
        //{ 
        //     UploadModel last = db.Db.Queryable<UploadModel>().Where((it) => it.detectionResult !=null && it.detectionResult.Length > 0 && !it.detectionResult.Equals("跳过"))
        //    .OrderBy((it) => it.id, OrderByType.Desc)
        //    .First();

        //    UploadModel um = db.Db.Queryable<UploadModel>()
        //   .Mapper((it) => it.project, (it) => it.projectId)
        //   .Mapper((it) => it.patient, (it) => it.patientId)
        //   .Where((it) => it.detectionResult == null || it.detectionResult.Length<=0)
        //   .OrderBy((it) => it.id, OrderByType.Desc)
        //   .First();
        //    return um;
        //}
    }
}

