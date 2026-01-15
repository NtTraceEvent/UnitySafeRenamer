using dnlib.DotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitySafeRenamer.Backend
{
    internal class WaterMark
    {
        public static void AddWaterMark(ModuleDefMD module)
        {
            foreach (var types in module.Types)
            {
                if (types == null || types.Name.Contains("cctor") || types.Name.Contains("ctor") || types.IsGlobalModuleType || types.HasCustomAttributes)
                {
                    continue;
                }
                var waterMarkTypeRef = new TypeRefUser(module, "UnityRenamer", "UnityRenamerAttribute");
                foreach (MethodDef methods in types.Methods)
                {
                    if (methods == null || methods.HasCustomAttributes)
                    {
                        continue;
                    }
                   var ctorSig = MethodSig.CreateInstance(module.CorLibTypes.Void, module.CorLibTypes.String, module.CorLibTypes.String);
                   var ctorRef = new MemberRefUser(module, ".ctor", ctorSig, waterMarkTypeRef);
                   var customAttr = new CustomAttribute(ctorRef);
                   customAttr.ConstructorArguments.Add(new CAArgument(module.CorLibTypes.String, "This File Was Processed By UnitySafe Renamer Made By F_0"));
                   customAttr.ConstructorArguments.Add(new CAArgument(module.CorLibTypes.String, "https://github.com/NtTraceEvent/UnitySafeRenamer"));
                   if (!methods.HasCustomAttributes)
                   {
                        methods.CustomAttributes.Add(customAttr);
                   }
                }
            }
        }
    }
}
