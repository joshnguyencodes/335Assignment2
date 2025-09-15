using Models;
using System.Text;

namespace Helper
{
    public class CalendarOutputFormatter
    {
        public static string FormatAsICalendar(Event eventItem, string prodId)
        {
            var dtStamp = DateTime.UtcNow.ToString("yyyyMMdd'T'HHmmss'Z'");

            var sb = new StringBuilder();
            sb.AppendLine("BEGIN:VCALENDAR");
            sb.AppendLine("VERSION:2.0");
            sb.AppendLine($"PRODID:{prodId}");
            sb.AppendLine("BEGIN:VEVENT");
            sb.AppendLine($"UID:{eventItem.Id}");
            sb.AppendLine($"DTSTAMP:{dtStamp}");
            sb.AppendLine($"DTSTART:{eventItem.Start}");
            sb.AppendLine($"DTEND:{eventItem.End}");
            sb.AppendLine($"SUMMARY:{eventItem.Summary}");
            sb.AppendLine($"DESCRIPTION:{eventItem.Description}");
            sb.AppendLine($"LOCATION:{eventItem.Location}");
            sb.AppendLine("END:VEVENT");
            sb.AppendLine("END:VCALENDAR");
            return sb.ToString();

        }

    }
}