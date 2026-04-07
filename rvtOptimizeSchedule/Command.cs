using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using rvtOptimizeSchedule.Models;
using rvtOptimizeSchedule.Views;
using System;
using System.Collections.Generic;
using System.Linq;

namespace rvtOptimizeSchedule
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]

    public class Command : IExternalCommand
    {
        internal static UIApplication uiapp;
        internal static UIDocument uidoc;
        internal static Document doc;

        const string commandName = "Оптимизация ВРС/ВРБ";

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            uiapp = commandData.Application;
            uidoc = uiapp.ActiveUIDocument;
            doc = uidoc.Document;

            try
            {
                RevitModel rvtModel = new RevitModel(uiapp, commandName);

                List<ViewSchedule> schedules = rvtModel.GetSchedules();

                if (schedules.Any())
                {
                    using (Transaction transaction = new Transaction(doc))
                    {
                        transaction.Start("OptimizeSchedule");

                        rvtModel.HideFields(schedules);

                        transaction.Commit();
                    }
                }

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                new MessageWindow(commandName, ex.Message + "\n\n" + ex.StackTrace).ShowDialog();
                return Result.Cancelled;
            }
        }
    }
}
