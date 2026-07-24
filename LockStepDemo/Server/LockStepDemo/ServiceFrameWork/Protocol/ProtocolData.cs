using LockStepDemo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Protocol
{
    class ProtocolData
    {
        public const int TYPE_string = 1;
        public const int TYPE_int32 = 2;
        public const int TYPE_double = 3;
        public const int TYPE_bool = 4;
        public const int TYPE_custom = 5;

        public const int TYPE_int8 = 6;
        public const int TYPE_int16 = 7;
        public const int RT_repeated = 1;
        public const int RT_equired = 0;

        public const string c_ProtocolFileName = "ProtocolInfo";
        public const string c_methodNameInfoFileName = "MethodInfo";

        static Dictionary<int, string> s_methodNameInfo;
        static Dictionary<string, int> s_methodIndexInfo;
        static Dictionary<string, List<Dictionary<string, object>>> s_protocolInfo;

        public static Dictionary<int, string> MethodNameInfo {
            get {

                if(s_methodNameInfo == null)
                {
                    Init();
                }

                return s_methodNameInfo;
            }
            set => s_methodNameInfo = value; }
        public static Dictionary<string, int> MethodIndexInfo {
            get {

                if (s_methodIndexInfo == null)
                {
                    Init();
                }

                return s_methodIndexInfo;
            }
            set => s_methodIndexInfo = value; }
        public static Dictionary<string, List<Dictionary<string, object>>> ProtocolInfo {
            get {

                if (s_protocolInfo == null)
                {
                    Init();
                }

                return s_protocolInfo;
            }
            set => s_protocolInfo = value; }

        static void Init()
        {
            s_protocolInfo = ProtocolParser.ReadProtocolInfo(FileTool.ReadStringByFile(Environment.CurrentDirectory + "/Network/" + c_ProtocolFileName + ".txt"));
            ProtocolParser.ReadMethodNameInfo(
                out s_methodNameInfo,
                out s_methodIndexInfo,
                FileTool.ReadStringByFile(Environment.CurrentDirectory + "/Network/" + c_methodNameInfoFileName + ".txt"));
        }
    }
}
