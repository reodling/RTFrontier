# Unity Scripts boundary

Gameplay C# lives in the code-first SDK project at `src/RTFrontier/` (compiled to
`RTFrontier.dll` against real game assemblies or the compile-only stubs). This
folder holds the Unity assembly definition for the content-only Owlmod tree;
do not duplicate `Main.cs` here. When packaging a Unity-built bundle, place the
compiled `RTFrontier.dll` into the built modification's `Assemblies/` folder.
