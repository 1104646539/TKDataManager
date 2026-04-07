using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Prism.Commands;
using Prism.Mvvm;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using TKDataManager.model;
using TKDataManager.sql;

namespace TKDataManager.ViewModels
{
    class DetailsDialogViewModel : BindableBase
    {
        private UploadModel _uploadModel;
        public UploadModel UploadModel { get { return _uploadModel; } set { _uploadModel = value; } }
        private ISeries[] _series;
        public ISeries[] Series { get => _series; set => SetProperty(ref _series, value); }
        private Axis[] _xAxes;
        public Axis[] XAxes { get => _xAxes; set => SetProperty(ref _xAxes, value); }


        public DrawMarginFrame Frame { get; set; } =
     new DrawMarginFrame()
     {
         Fill = new SolidColorPaint
         {
             Color = new SKColor(255, 255, 255, 255)
         },
         Stroke = new SolidColorPaint
         {
             Color = new SKColor(220, 220, 220, 255),

             StrokeThickness = 1
         },
     };

        //主题色
        public static Color PrimaryColor = Color.FromRgb(50, 108, 243);
        //次主题色
        public static Color SecondaryColor = Colors.Lime;

        public static SKColor SKPrimaryColor = new SKColor(PrimaryColor.R, PrimaryColor.G, PrimaryColor.B, PrimaryColor.A);

        public Action closeAction;

        public DelegateCommand CommandClose { get; set; }

        public void refreshChart()
        {
            CommandClose = new DelegateCommand(ClickClose);
            _uploadModel = SqlHelper.getInstance().queryUploadModelPoint(_uploadModel);
            if (_uploadModel == null || _uploadModel.project == null || _uploadModel.points == null) { return; }
            ObservablePoint[] observablePoints;
            string points =  _uploadModel.points.ToString().Replace("[", "").Replace("]", "");
            string[] strs = points.Split(',');
            int scanStart = int.Parse("0");
            int[] pos = new int[strs.Length];
            observablePoints = new ObservablePoint[strs.Length];
            for (int i = 0; i < strs.Length; i++)
            {
                try
                {
                    pos[i] = Int32.Parse(strs[i]);
                }
                catch
                {
                    pos[i] = 0;
                }
                observablePoints[i] = new ObservablePoint(scanStart + i, pos[i]);
            }

            //设置曲线的值
            Series = new ISeries[] {
                new LineSeries<ObservablePoint>
            {
            Values = observablePoints,
            Name="",
            GeometrySize=1,
            Fill =null,
            GeometryStroke= new SolidColorPaint
            {
                 Color = SKPrimaryColor,
            },
            //曲线的属性
            Stroke= new SolidColorPaint
            {
                 Color = SKPrimaryColor,
                StrokeThickness = 1
            },
        }
            };

            XAxes = new Axis[]
    {
                new Axis
                {
                    //MinLimit = int.Parse(_uploadModel.project.ScanStart),
                    //MaxLimit = int.Parse(_uploadModel.project.ScanEnd),
                    Position =new LiveChartsCore.Measure.AxisPosition(),
                    ForceStepToMin = false,
                    MinStep = 1,
                    TextSize = 14,
                    ShowSeparatorLines=false,
                    //SeparatorsPaint = new SolidColorPaint
                    //{
                    //    Color = SKColors.Gray,
                    //    StrokeThickness = 2
                    //},
                }
    };
        }
        public void ClickClose() {
            closeAction?.Invoke();
        }
    }
}
