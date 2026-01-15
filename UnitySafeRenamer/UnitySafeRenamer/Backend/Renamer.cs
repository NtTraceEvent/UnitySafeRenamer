using dnlib.DotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Bunifu.UI.WinForms.BunifuPictureBox;

namespace UnitySafeRenamer.Backend
{
    internal class Renamer
    {
        private static readonly string[] blackListedMethods = { "Awake", "OnEnable", "Start", "FixedUpdate", "Update", "LateUpdate", "OnDisable", "OnDestroy", "Reset", "OnValidate", "OnGUI", "OnPreCull", "OnBecameVisible", "OnBecameInvisible", "OnWillRenderObject", "OnRenderObject", "OnPostRender", "OnRenderImage", "OnDrawGizmos", "OnDrawGizmosSelected", "OnCollisionEnter", "OnCollisionStay", "OnCollisionExit", "OnTriggerEnter", "OnTriggerStay", "OnTriggerExit", "OnCollisionEnter2D", "OnCollisionStay2D", "OnCollisionExit2D", "OnTriggerEnter2D", "OnTriggerStay2D", "OnTriggerExit2D", "OnAnimatorMove", "OnAnimatorIK", "OnMouseDown", "OnMouseUp", "OnMouseUpAsButton", "OnMouseEnter", "OnMouseExit", "OnMouseOver", "OnMouseDrag", "OnApplicationFocus", "OnApplicationPause", "OnApplicationQuit", "OnAudioFilterRead", "OnBeforeSerialize", "OnAfterDeserialize", "OnServerInitialized", "OnConnectedToServer", "OnDisconnectedFromServer", "OnFailedToConnect", "OnPlayerConnected", "OnPlayerDisconnected", "OnNetworkInstantiate", "SetUp", "TearDown", "OneTimeSetUp", "OneTimeTearDown","Prefix","Postfix" };
        public static void RenameMethods(ModuleDefMD module)
        {
            if (module != null)
            {
                foreach (var types in module.Types)
                {
                    if (types == null)
                    {
                        continue;
                    }
                    foreach (var methods in types.Methods)
                    {
                        if (methods.IsConstructor)
                        {
                            continue;
                        }
                        if (!blackListedMethods.Contains(methods.Name.String))
                        {
                            methods.Name = StringGen.GenerateRandomString(100);
                        }
                    }
                }
            }
        }
        public static void RenameArgs(ModuleDefMD module)
        {
            if (module != null)
            {
                foreach (var types in module.Types)
                {
                    if (types == null)
                    {
                        continue;
                    }
                    foreach (var methods in types.Methods)
                    {
                        if (methods.IsConstructor || blackListedMethods.Contains(methods.Name.String))
                        {
                            continue;
                        }
                        foreach (var args in methods.Parameters)
                        {
                            if (args.ParamDef == null || args.Name == null)
                            {
                                continue;
                            }
                            args.ParamDef.Name = StringGen.GenerateRandomString(100);
                            args.Name = StringGen.GenerateRandomString(100);
                        }
                    }
                }
            }
        }
        public static void RenameClasses(ModuleDefMD module)
        {
            if (module != null)
            {
                foreach (var types in module.Types)
                {
                    if (types.IsGlobalModuleType || types.Name.Contains("ctor") || types.Name.Contains("cctor"))
                    {
                        continue;
                    }
                    types.Name = StringGen.GenerateRandomString(100);
                }
            }
        }
        public static void RenameNamespaces(ModuleDefMD module)
        {
            if (module != null)
            {
                foreach (var typeRefs in module.GetTypeRefs())
                {
                    if (typeRefs != null)
                    {
                        if (typeRefs.Name.Contains("ctor") || typeRefs.Name.Contains("cctor") || typeRefs.Module != module)
                        {
                            continue;
                        }
                        if (typeRefs != null)
                        {
                            if (typeRefs.ResolutionScope == module)
                            {
                                typeRefs.Namespace = StringGen.GenerateRandomString(100);
                            }
                        }
                    }
                }
                foreach (var typeDefs in module.GetTypes())
                {
                    if (typeDefs != null)
                    {
                        if (typeDefs.IsGlobalModuleType || typeDefs.Name.Contains("ctor") || typeDefs.Name.Contains("cctor") || typeDefs.Module != module)
                        {
                            continue;
                        }
                        if (typeDefs != null)
                        {
                            typeDefs.Namespace = StringGen.GenerateRandomString(100);
                        }
                    }
                }
            }
        }
        public static void RenameFields(ModuleDefMD module)
        {
            if (module != null)
            { 
                foreach (var types in module.Types)
                {
                    if (types == null)
                    {
                        continue;
                    }
                    foreach (var field in types.Fields)
                    {
                        field.Name = StringGen.GenerateRandomString(100);
                    }
                }
            }
        }
    }
}
