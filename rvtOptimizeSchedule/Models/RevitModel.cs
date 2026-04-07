using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using rvtOptimizeSchedule.Views;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace rvtOptimizeSchedule.Models
{
    public class RevitModel
    {
        private UIDocument uidoc = null;
        private Document doc = null;

        private string _commandName;


        public RevitModel(UIApplication uiapp, string commandName)
        {
            uidoc = uiapp.ActiveUIDocument;
            doc = uidoc.Document;

            _commandName = commandName;
        }


        public List<ViewSchedule> GetSchedules()
        {
            List<ViewSchedule> schedules = new List<ViewSchedule>();

            var selectedElementIds = uidoc.Selection.GetElementIds();

            if (doc.ActiveView is ViewSchedule)
            {
                ViewSchedule schedule = doc.ActiveView as ViewSchedule;

                if (IsTargetViewSchedule(schedule))
                {
                    schedules.Add(schedule);
                }
            }
            else if (selectedElementIds.Count > 0)
            {
                foreach (ElementId selectedElementId in selectedElementIds)
                {
                    Element element = doc.GetElement(selectedElementId);

                    if (element is ScheduleSheetInstance)
                    {
                        ViewSchedule schedule = doc.GetElement((element as ScheduleSheetInstance).ScheduleId) as ViewSchedule;

                        if (IsTargetViewSchedule(schedule))
                        {
                            schedules.Add(schedule);
                        }
                    }
                    else if (element is ViewSchedule)
                    {
                        ViewSchedule schedule = element as ViewSchedule;

                        if (IsTargetViewSchedule(schedule))
                        {
                            schedules.Add(schedule);
                        }
                    }
                }
            }

            if (!schedules.Any())
            {
                new MessageWindow(_commandName, "Выберите ведомость!").ShowDialog();

                if (doc.ActiveView is ViewSheet)
                {
                    try
                    {
                        Reference pickElement = uidoc.Selection.PickObject(ObjectType.Element, new ScheduleSheetInstanceFilter(), "Выбор ВРС или ВРБ:");

                        if (pickElement != null)
                        {
                            Element element = doc.GetElement(pickElement.ElementId);

                            ViewSchedule schedule = doc.GetElement((element as ScheduleSheetInstance).ScheduleId) as ViewSchedule;

                            if (IsTargetViewSchedule(schedule))
                            {
                                schedules.Add(schedule);
                            }
                            else
                            {
                                new MessageWindow(_commandName, "Выбранная спецификация не является ВРС или ВРБ!").ShowDialog();
                            }
                        }
                    }
                    catch { }
                }
            }

            return schedules;
        }


        private bool IsTargetViewSchedule(ViewSchedule schedule)
        {
            string fieldName = schedule.Definition.GetField(0).GetName();

            if (fieldName.Contains("_ВРС_") || fieldName.Contains("_ВРБ_"))
            {
                return true;
            }
            return false;
        }


        class ScheduleSheetInstanceFilter : ISelectionFilter
        {
            public bool AllowElement(Element e)
            {
                return e is ScheduleSheetInstance;
            }
            public bool AllowReference(Reference r, XYZ p)
            {
                return false;
            }
        }


        public void HideFields(List<ViewSchedule> schedules)
        {
            foreach (ViewSchedule schedule in schedules)
            {
                bool showTitleState = schedule.Definition.ShowTitle;
                bool showHeadersState = schedule.Definition.ShowHeaders;

                int fieldCount = schedule.Definition.GetFieldCount();

                int startFieldIndex = 0;
                int endFieldIndex = 0;

                int startColumnNumber = 0;

                for (int fieldIndex = 0; fieldIndex < fieldCount; fieldIndex++)
                {
                    ScheduleField field = schedule.Definition.GetField(fieldIndex);

                    string fieldName = field.GetName();

                    if (startFieldIndex == 0)
                    {
                        if (fieldName.StartsWith("Арм_") || fieldName.StartsWith("ЗД_") || fieldName.StartsWith("B"))
                        {
                            startFieldIndex = fieldIndex;
                            break;
                        }
                        else
                        {
                            if (!field.IsHidden)
                            {
                                startColumnNumber++;
                            }
                        }
                    }
                }

                for (int fieldIndex = startFieldIndex; fieldIndex < fieldCount; fieldIndex++)
                {
                    ScheduleField field = schedule.Definition.GetField(fieldIndex);

                    string fieldName = field.GetName();

                    if (fieldName.Contains("онец") && fieldName.Contains("пецификац"))
                    {
                        endFieldIndex = fieldIndex;
                        field.IsHidden = true;
                        break;
                    }
                    else
                    {
                        field.IsHidden = false;
                    }
                }

                for (int fieldIndex = endFieldIndex; fieldIndex < fieldCount; fieldIndex++)
                {
                    schedule.Definition.GetField(fieldIndex).IsHidden = true;
                }

                schedule.Definition.ShowTitle = false;
                schedule.Definition.ShowHeaders = false;

                int rowCount = schedule.GetTableData().GetSectionData(SectionType.Body).NumberOfRows;

                NumberFormatInfo formatInfo = new NumberFormatInfo();
                formatInfo.NumberDecimalSeparator = ",";

                for (int fieldIndex = startFieldIndex; fieldIndex < endFieldIndex; fieldIndex++)
                {
                    ScheduleField field = schedule.Definition.GetField(fieldIndex);
                    string fieldName = field.GetName();

                    for (int row = 0; row < rowCount; row++)
                    {
                        string cell = schedule.GetCellText(SectionType.Body, row, startColumnNumber);

                        if (double.TryParse(cell, NumberStyles.Any, formatInfo, out double result))
                        {
                            if (result > 0)
                            {
                                field.IsHidden = false;
                                break;
                            }
                            else
                            {
                                field.IsHidden = true;
                            }
                        }
                    }
                    startColumnNumber++;
                }

                schedule.Definition.ShowTitle = showTitleState;
                schedule.Definition.ShowHeaders = showHeadersState;
            }
        }
    }
}

