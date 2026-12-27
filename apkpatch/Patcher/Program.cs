using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

// args: Managed folder, MuhamedPatch.dll
var resolver = new DefaultAssemblyResolver();
resolver.AddSearchDirectory(args[0]);
var path = args[0] + "/Assembly-CSharp.dll";
using var game = AssemblyDefinition.ReadAssembly(path, new ReaderParameters { AssemblyResolver = resolver, InMemory = true });
using var patch = AssemblyDefinition.ReadAssembly(args[1]);
var hooks = patch.MainModule.GetType("MuhamedPatch.Hooks");

Hook("Ballance2.Game.GamePlay.GamePlayManager", "_InitAndStart", "BeforeStart", true);
Hook("Ballance2.Game.GamePlay.BallManager", "_FlushCurrentBallAllStatus", "FixCamera", false);
Hook("Ballance2.Menu.GamePlayUIControl", "ReBuildMobileKeyPad", "BuildControls", false);
Hook("Ballance2.Menu.MobileControlSettingsUIControl", "Start", "AddSettings", false);
game.Write(path);

void Hook(string type, string method, string hook, bool atStart)
{
    var target = game.MainModule.GetType(type)?.Methods.SingleOrDefault(m => m.Name == method)
                 ?? throw new Exception($"Not found: {type}.{method}");
    var call = game.MainModule.ImportReference(hooks.Methods.Single(m => m.Name == hook));
    var il = target.Body.GetILProcessor();
    if (atStart)
    {
        var first = target.Body.Instructions[0];
        il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
        il.InsertBefore(first, il.Create(OpCodes.Call, call));
    }
    else
    {
        foreach (var ret in target.Body.Instructions.Where(i => i.OpCode == OpCodes.Ret).ToList())
        {
            // Reuse the old instruction so that jumps to it still run the hook
            ret.OpCode = OpCodes.Ldarg_0;
            var c = il.Create(OpCodes.Call, call);
            il.InsertAfter(ret, c);
            il.InsertAfter(c, il.Create(OpCodes.Ret));
        }
    }
    Console.WriteLine($"Patched {type}.{method}");
}
