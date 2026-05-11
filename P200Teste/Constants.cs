using System;
using System.Collections.Generic;
using System.Text;

namespace XMLData
{
    class Constants
    {
        public const string ConfigFileName = "UARTConfig.xml";
        public const string PPVersionName = "Versions.xml";
        public const string PPKeysName = "Keys.xml";
        public const string ManCmdFileName = "manualCommands.xml";
        public const string CommandIDsFileName = "CommandIDs.xml";
        public const string FieldsFileName = "Fields.xml";
        public const string AIDsFileName = "AIDs.xml";
        public const string PKsFileName = "PKs.xml";

        public const string RootDirectory = "Database\\";
        
        public const string ManualCmdsDirectory = RootDirectory + "ManualCmds\\";
        public const string CommandsDirectory = RootDirectory + "Commands\\";
        public const string ConfigDirectory = RootDirectory + "Config\\";
        public const string InitsDirectory = RootDirectory + "Inits\\";
    }
}
