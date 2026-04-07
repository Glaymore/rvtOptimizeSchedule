using Autodesk.Revit.UI;
using System;
using System.Linq;
using System.Reflection;
using System.Windows.Media.Imaging;

namespace rvtOptimizeSchedule
{
    internal class rvtOptimizeScheduleApp : IExternalApplication
    {
        private const string TabName = "DOGMA_КР";
        private const string PanelName = "Спецификации";
        private const string HelpURLPath = "https://apilc.1dogma.ru/pages/viewpage.action?pageId=51085794";

        public Result OnStartup(UIControlledApplication application)
        {
            try
            {
                string assemblyName = Assembly.GetExecutingAssembly().Location;
                try
                {
                    application.CreateRibbonTab(TabName);
                }
                catch { }

                RibbonPanel ribbonPanel = application.GetRibbonPanels(TabName).FirstOrDefault(p => p.Name == PanelName);

                if (ribbonPanel == null)
                {
                    ribbonPanel = application.CreateRibbonPanel(TabName, PanelName);
                }

                PushButtonData buttonData = new PushButtonData(name: "OptimizeSchedule", text: $"Оптимизация{Environment.NewLine}ВРС/ВРБ", assemblyName: assemblyName, className: "rvtOptimizeSchedule.Command");

                PushButton pushButton = ribbonPanel.AddItem(buttonData) as PushButton;

                pushButton.Image = new BitmapImage(new Uri(@"pack://application:,,,/rvtOptimizeSchedule;component/Icons/Icon_32.ico"));
                pushButton.LargeImage = new BitmapImage(new Uri(@"pack://application:,,,/rvtOptimizeSchedule;component/Icons/Icon_32.ico"));
                pushButton.ToolTip = "Обрабатывает спецификации ВРС и ВРБ, отображая только столбцы, которые содержат значения больше нуля.";

                pushButton.SetContextualHelp(new ContextualHelp(ContextualHelpType.Url, HelpURLPath));

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error: rvtOptimizeSchedule", ex.StackTrace);
                return Result.Failed;
            }
        }
        public Result OnShutdown(UIControlledApplication application)
        {
            try
            {
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error: rvtOptimizeSchedule", ex.StackTrace);
                return Result.Failed;
            }
        }
    }
}
