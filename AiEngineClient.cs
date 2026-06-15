using System;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MA301_Live_Monitor
{
    public static class AiEngineClient
    {
        private static readonly HttpClient client = new HttpClient();
        public static string AiUrl = "http://127.0.0.1:8088/analyze";

        public static async Task SendWindowAsync(
            string sensorId,
            string zoneId,
            int sampleRate,
            string unit,
            double[] x,
            double[] y,
            double[] z,
            double startTime,
            double endTime)
        {
            try
            {
                string json = BuildJson(sensorId, zoneId, sampleRate, unit, x, y, z, startTime, endTime);
                using (var content = new StringContent(json, Encoding.UTF8, "application/json"))
                {
                    await client.PostAsync(AiUrl, content).ConfigureAwait(false);
                }
            }
            catch
            {
                // Keep monitoring software stable even if Python AI engine is not running.
                // You may log this if needed, but avoid message box/log spam during live data.
            }
        }

        private static string BuildJson(
            string sensorId,
            string zoneId,
            int sampleRate,
            string unit,
            double[] x,
            double[] y,
            double[] z,
            double startTime,
            double endTime)
        {
            var sb = new StringBuilder();
            sb.Append("{");
            sb.AppendFormat("\"sensor_id\":\"{0}\",", Escape(sensorId));
            sb.AppendFormat("\"zone_id\":\"{0}\",", Escape(zoneId));
            sb.AppendFormat(CultureInfo.InvariantCulture, "\"sample_rate\":{0},", sampleRate);
            sb.AppendFormat("\"unit\":\"{0}\",", Escape(unit));
            sb.AppendFormat(CultureInfo.InvariantCulture, "\"start_time\":{0},", startTime);
            sb.AppendFormat(CultureInfo.InvariantCulture, "\"end_time\":{0},", endTime);
            sb.Append("\"x\":"); AppendArray(sb, x); sb.Append(",");
            sb.Append("\"y\":"); AppendArray(sb, y); sb.Append(",");
            sb.Append("\"z\":"); AppendArray(sb, z);
            sb.Append("}");
            return sb.ToString();
        }

        private static void AppendArray(StringBuilder sb, double[] arr)
        {
            sb.Append("[");
            for (int i = 0; i < arr.Length; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append(arr[i].ToString("G17", CultureInfo.InvariantCulture));
            }
            sb.Append("]");
        }

        private static string Escape(string s)
        {
            if (s == null) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}
