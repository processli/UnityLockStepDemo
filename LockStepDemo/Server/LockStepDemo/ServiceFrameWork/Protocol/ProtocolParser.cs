using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Protocol
{
    /// <summary>
    /// protocol 文本解析的公共逻辑，供 ProtocolData / ProtocolReceiveFilter / SyncSession 等共用，避免重复实现。
    /// </summary>
    public static class ProtocolParser
    {
        const int TYPE_string = 1;
        const int TYPE_int32 = 2;
        const int TYPE_double = 3;
        const int TYPE_bool = 4;
        const int TYPE_custom = 5;
        const int TYPE_int8 = 6;
        const int TYPE_int16 = 7;

        const int RT_repeated = 1;
        const int RT_equired = 0;

        static readonly Regex s_MessageRgx = new Regex(@"^message\s(\w+)");
        static readonly Regex s_TypeRgx = new Regex(@"^\s+\w+\s+(\w+)\s+\w+");
        static readonly Regex s_NameRgx = new Regex(@"^\s+\w+\s+\w+\s+(\w+)");
        static readonly Regex s_MethodRgx = new Regex(@"^(\d+),(\w+)");

        enum AnalysisProtocolStatus
        {
            None,
            Message
        }

        #region 读取protocol信息

        public static Dictionary<string, List<Dictionary<string, object>>> ReadProtocolInfo(string content)
        {
            Dictionary<string, List<Dictionary<string, object>>> protocolInfo = new Dictionary<string, List<Dictionary<string, object>>>();

            AnalysisProtocolStatus currentStatus = AnalysisProtocolStatus.None;
            List<Dictionary<string, object>> msgInfo = new List<Dictionary<string, object>>();

            string[] lines = content.Split('\n');

            for (int i = 0; i < lines.Length; i++)
            {
                string currentLine = lines[i];

                if (currentStatus == AnalysisProtocolStatus.None)
                {
                    if (currentLine.Contains("message"))
                    {
                        string msgName = s_MessageRgx.Match(currentLine).Groups[1].Value;

                        msgInfo = new List<Dictionary<string, object>>();

                        if (protocolInfo.ContainsKey(msgName))
                        {
                            //Logger.Debug("protocol 有重复的Key! :" + msgName);
                            //Debug.LogError("protocol 有重复的Key! :" + msgName);
                        }
                        else
                        {
                            protocolInfo.Add(msgName, msgInfo);
                        }

                        currentStatus = AnalysisProtocolStatus.Message;
                    }
                }
                else
                {
                    if (currentLine.Contains("}"))
                    {
                        currentStatus = AnalysisProtocolStatus.None;
                        msgInfo = null;
                    }
                    else
                    {
                        if (currentLine.Contains("required"))
                        {
                            Dictionary<string, object> currentFeidInfo = new Dictionary<string, object>();

                            currentFeidInfo.Add("spl", RT_equired);

                            AddName(currentLine, currentFeidInfo);
                            AddType(currentLine, currentFeidInfo);

                            msgInfo.Add(currentFeidInfo);
                        }
                        else if (currentLine.Contains("repeated"))
                        {
                            Dictionary<string, object> currentFeidInfo = new Dictionary<string, object>();

                            currentFeidInfo.Add("spl", RT_repeated);

                            AddName(currentLine, currentFeidInfo);
                            AddType(currentLine, currentFeidInfo);

                            msgInfo.Add(currentFeidInfo);
                        }
                    }
                }
            }

            return protocolInfo;
        }

        static void AddType(string currentLine, Dictionary<string, object> currentFeidInfo)
        {
            if (currentLine.Contains("int32"))
            {
                currentFeidInfo.Add("type", TYPE_int32);
            }
            else if (currentLine.Contains("int16"))
            {
                currentFeidInfo.Add("type", TYPE_int16);
            }
            else if (currentLine.Contains("int8"))
            {
                currentFeidInfo.Add("type", TYPE_int8);
            }
            else if (currentLine.Contains("string"))
            {
                currentFeidInfo.Add("type", TYPE_string);
            }
            else if (currentLine.Contains("double"))
            {
                currentFeidInfo.Add("type", TYPE_double);
            }
            else if (currentLine.Contains("bool"))
            {
                currentFeidInfo.Add("type", TYPE_bool);
            }
            else
            {
                currentFeidInfo.Add("type", TYPE_custom);
                currentFeidInfo.Add("vp", s_TypeRgx.Match(currentLine).Groups[1].Value);
            }
        }

        static void AddName(string currentLine, Dictionary<string, object> currentFeidInfo)
        {
            currentFeidInfo.Add("name", s_NameRgx.Match(currentLine).Groups[1].Value);
        }

        #endregion

        #region 读取消息号映射

        public static void ReadMethodNameInfo(out Dictionary<int, string> methodNameInfo, out Dictionary<string, int> methodIndexInfo, string content)
        {
            methodNameInfo = new Dictionary<int, string>();
            methodIndexInfo = new Dictionary<string, int>();

            string[] lines = content.Split('\n');

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Contains(","))
                {
                    var res = s_MethodRgx.Match(lines[i]);

                    string index = res.Groups[1].Value;
                    string indexName = res.Groups[2].Value;

                    methodNameInfo.Add(int.Parse(index), indexName);
                    methodIndexInfo.Add(indexName, int.Parse(index));
                }
            }
        }

        #endregion
    }
}
