# REQUIRED UNITY VERSION

**This branch needs Unity 6000.5.7f1. Use exactly that build.**

- It is the editor the Escape From Tarkov 1.3.5 client was built with (client builds 48914 and 48982). Everything in this branch was built and checked with it.
- The Unity project is the `WTT-SDK-Unity6` folder.
- For the Unity 2022 client (EFT 0.16, SPT 4.0) use the `main` branch, which needs Unity 2022.3.43f1.

# PREREQUISITES
- [Git](https://git-scm.com/install/windows)

# INSTALL
- Download the .7z file under the latest release
- Extract the .7z file to a folder that you are okay with using to store your unity projects
- Install the [Unity Hub](https://docs.unity.com/en-us/hub/install-hub-win-mac)
- Once you have the Unity Hub installed, ensure you are in the projects tab on the left side of the Unity Hub and click the "Add" button in the top right of the window and add project from disk
- Navigate to where you extracted the .7z file and select the folder you extracted from the .7z file, this is your unity project
- Follow the prompts to install Unity version 6000.5.7f1 and related prerequisite software, such as VSCode. If the Hub offers another 6000.5 build, pick 6000.5.7f1 from the download archive instead
- Click on the unity project that is now in your unity hub and wait for it to open

# USING THE SDK

This branch of the SDK is intended for the production of assets for the Escape From Tarkov 1.3.5 client, which runs on Unity 6.
This SDK uses and is dependent on Tarkin's bundle imposter tool, found [here](https://github.com/bmpq/AssetBundles-Browser-Imposter). It is an amazing tool for modding in general, not just tarkov.

### SDK Theory of Operation
The general way the SDK works is by allowing you to build items using references to scripts that are used in Escape From Tarkov and references to assets that are included in the base game without needing to actually include them in your built assets, saving space. The asset replacement is done with the bundle imposter tool which replaces the physical asset with a reference to the asset path ID and the CAB ID of the bundle it is stored in. Think of this like a house number and street address.

The SDK automatically does this when you build your bundles in the Asset Bundle Browser menu. If you have new assets from the base game that you would like to reference, all you need to do is check the "Is Imposter" box in the properties of the asset and fill out the path ID and CAB ID information, found in the bundle you ripped the assets from. Then you must have the assets build to a bundle to represent the bundle they came from in the base game. You will get errors if you have assets with different CAB-IDs assigned to their imposter imformation building to the same bundle. You must separately package each CAB-ID.

### [SDK GENERAL USAGE AND MORE IS COVERED IN THIS GOOGLE DOCUMENT](https://docs.google.com/document/d/1BwaceD-tBaoYuA7reF_Dj-FChIJeC6L4Gy7oSpkMCio/edit?usp=sharing)

# UNITY 6 BRANCH

The `unity6` branch is this SDK on Unity 6000.5.7f1, the editor the 1.3.5 client was built with. The project folder was renamed from `WTT-SDK-2022` to `WTT-SDK-Unity6`.

### What changed
- Both tool packages are embedded under `Packages/` so they can be patched. The asset bundle browser needed Unity 6's generic `TreeView` classes and the dumper one renamed property. Neither is fetched from GitHub any more.
- The six shaders that were kept as serialized 2022 shader assets crash the Unity 6 editor on import. Each is now a small source shader with the same name, properties, GUID and base game reference. It only has to preview, the build swaps it for the game's shader.
- The game's objects got new path IDs when the client moved to Unity 6. The CAB IDs stayed. All 170 base game references of the SDK now carry the Unity 6 IDs, which are the same in client builds 48914 and 48982.
- The script stubs under `Assets/Scripts` have the fields of client build 48982, in the client's order. Every `Assembly-CSharp` script that the client's own bundles use has a stub, and each one writes the same layout the client does. The scope data scripts (`ScopeData`, `ScopeReticle`, `ScopeEffectsData`, `ScopeNightVisionData`, `ScopeThermalVisionData`) moved out of `EFT.CameraControl` into the global namespace, as they did in the client.
- The stub folder only holds what building a bundle needs. That is the scripts the client's bundles use, the classes they derive from, the data types and enums their fields write, and the few types the SDK's own tools and assets use. Map and scene scripts such as `BotZone` and `LocationScene` are gone, because the client keeps those in its built-in scenes and loads none of them from a bundle.
- Types the client no longer has are removed, together with the methods and unwritten fields that used them. `ProFlareAtlas` and `ItemPreview` stay because SDK assets use them.
- A script that no client bundle uses and that a field only points at is an empty class. It exists so the field can be declared.
- Scripts the client keeps in its own assemblies (`RenderStack`, `uLipSync.Runtime`, `DissonanceVoip`, `Meta.XR.Audio`, `RootMotionTable`, `FastAnimatorController.PlayableAnimator`) have no stub. A stub in `Assembly-CSharp` would not bind to them.

### Building from the command line
`Unity.exe -batchmode -projectPath <project> -buildTarget Win64 -executeMethod AssetBundleBrowser.Imposter.ImposterBatchBuild.Build -imposterOutput <folder>` builds every labelled bundle the way the Asset Bundle Browser does.
