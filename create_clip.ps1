# Creates Unity AnimationClip YAML files with sprite PPtr curves
param(
    [string]$Folder,
    [string]$Name,
    [string[]]$SpriteTexGuids,
    [int[]]$SpriteInternalIds,
    [float]$FPS = 4,
    [bool]$Loop = $false
)

$frameCount = $SpriteTexGuids.Count
$stopTime = [math]::Round($frameCount / $FPS, 6)
$loopText = if ($Loop) { "1" } else { "0" }

# Build curve entries
$curveLines = @()
for ($i = 0; $i -lt $frameCount; $i++) {
    $time = [math]::Round($i / $FPS, 6)
    $curveLines += "    - time: $time`n      value: {fileID: 21300000, guid: $($SpriteTexGuids[$i]), type: 3}"
}
$curveBlock = ($curveLines -join "`n")

# Build pptrCurveMapping
$mappingLines = @()
for ($i = 0; $i -lt $frameCount; $i++) {
    $mappingLines += "    - {fileID: 21300000, guid: $($SpriteTexGuids[$i]), type: 3}"
}
$mappingBlock = ($mappingLines -join "`n")

$yaml = @"
%YAML 1.1
%TAG !u! tag:unity3d.com,2011:
--- !u!74 &7400000
AnimationClip:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_Name: $Name
  serializedVersion: 11
  m_Legacy: 0
  m_Compressed: 0
  m_UseHighQualityCurve: 1
  m_RotationCurves: []
  m_CompressedRotationCurves: []
  m_EulerCurves: []
  m_PositionCurves: []
  m_ScaleCurves: []
  m_FloatCurves: []
  m_PPtrCurves:
  - curve:
$curveBlock
    
    attribute: 0
    path: 
    classID: 212
    script: {fileID: 0}
  m_SampleRate: $FPS
  m_WrapMode: 0
  m_Bounds:
    m_Center: {x: 0, y: 0, z: 0}
    m_Extent: {x: 0, y: 0, z: 0}
  m_ClipBindingConstant:
    genericBindings:
    - serializedVersion: 2
      path: 0
      attribute: 0
      script: {fileID: 0}
      typeID: 212
      customType: 23
      isPPtrCurve: 1
    pptrCurveMapping:
$mappingBlock
  m_AnimationClipSettings:
    serializedVersion: 3
    m_AdditiveReferencePoseClip: {fileID: 0}
    m_AdditiveReferencePoseTime: 0
    m_StartTime: 0
    m_StopTime: $stopTime
    m_OrientationOffsetY: 0
    m_Level: 0
    m_CycleOffset: 0
    m_AdditiveType: 0
    m_BasePoseType: 0
    m_AdditiveSelectedAnimation: {fileID: 0}
    m_AdditiveSelectedAnimationFrameIndex: 0
    m_HasAdditiveReferencePose: 0
    m_LoopTime: $loopText
    m_LoopBlend: 0
    m_LoopBlendOrientation: 0
    m_LoopBlendPositionY: 0
    m_LoopBlendPositionXZ: 0
    m_KeepOriginalOrientation: 0
    m_KeepOriginalPositionY: 1
    m_KeepOriginalPositionXZ: 0
    m_HeightFromFeet: 0
    m_Mirror: 0
  m_EditorCurves: []
  m_EulerEditorCurves: []
  m_HasGenericRootTransform: 0
  m_HasMotionFloatCurves: 0
  m_Events: []
  m_Intervals: []
  m_ACLContext:
    ACLCompressionLevel: 0
    ACLCurvePrecision: 0.01
    UseACLCurve: 0
    UseACLFastSampleMode: 1
  m_MuscleEncodeContext:
    type: 0
    rotationError: 0
    positionError: 0
    scaleError: 0

"@

if (-not (Test-Path $Folder)) {
    New-Item -ItemType Directory -Path $Folder -Force | Out-Null
}
$animPath = Join-Path $Folder "$Name.anim"
[System.IO.File]::WriteAllText($animPath, $yaml, [System.Text.UTF8Encoding]::new($true))

# Write meta file
$metaPath = "$animPath.meta"
$metaGuid = [guid]::NewGuid().ToString("N")
$metaContent = @"
fileFormatVersion: 2
guid: $metaGuid
NativeFormatImporter:
  externalObjects: {}
  mainObjectFileID: 7400000
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"@
[System.IO.File]::WriteAllText($metaPath, $metaContent, [System.Text.UTF8Encoding]::new($true))
Write-Host "Created: $animPath ($frameCount frames)"
