# Customs Bridge preview

Open `CustomsBridge.unity`, or select **Customs Bridge** in either inspection tool's Scene dropdown. The scene uses `CustomsBridgeStage.prefab`.

- The HDRI is level and centered on the captured facing direction. The stage is centered at the origin for item preview; the original map position is recorded in `LightingCapture.json`.
- The sun uses the recorded intensity (0.8), color and direction, rotated into the panorama's heading frame.
- `CustomsBridgeEnvironment.cubemap` supplies the skybox and local reflections. Its vertical orientation follows Unity's native cubemap convention. The HDRI is imported as linear HDR data.
- Ambient lighting is estimated from the HDRI using spherical harmonics. Ambient strength (0.35) and reflection strength (0.65) are adjustable in `InspectionScenes.asset`; these strengths are estimates, not measurements of the game's custom ambient renderer.
- The scene uses a 60-degree preview lens for outdoor context; item framing and PreviewPivot settings still apply.
- The bridge surroundings are an HDRI backdrop, without reconstructed map geometry or parallax. Additional distance fog is disabled because the panorama already contains captured fog.
- The capture omits some game-specific winter snow, custom ambient rendering and post effects. `CaptureReference.png` records the displayed game view for comparison; it includes the original weapon, while the HDRI does not.

The registered scene list is stored in `Assets/Editor/InspectionScreen/InspectionScenes.asset`. Only Inspection Window and Customs Bridge are registered. Scene references use Unity GUIDs, so asset moves preserve them. Open/save the relevant scene or edit its stage prefab to change the camera and directional lights. Ambient/reflection preview settings are stored in the registry entry.

## Outdoor controls

Left drag rotates the item. Horizontal right drag rotates the scene, skybox, sun, ambient fill and reflections together (yaw only; vertical movement is ignored) while the item and camera stay fixed. Scrolling has no inspect-window distance limits, and resizing preserves outdoor zoom. Scene changes and Reset restore the original PreviewPivot pose. Newly opened windows and newly selected items start on Inspection Window; the environment choice is not serialized between sessions.
