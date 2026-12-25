using System;
using UnityEngine;

/// <summary>
/// 一关九块拼图的完整数据。第一关沿用原wukong九片与wk完整图；第2-9关由
/// 编辑器构建器把新增皮影图片切出的九片和对应完整预览图填入GuessLevelController。
/// 设计目的：让JigsawManager按当前关卡切换piecesSprites/resultSprite，而不是所有关卡共用第一关。
/// </summary>
// Stage-9 data contract / maintainer notes:
// * This is a plain serializable class in the default Assembly-CSharp (same assembly
//   as the legacy GuessLevelController, JigsawManager and JigsawPiece scripts), so
//   the original scene components can serialize it without asmdef reference changes.
// * levelName is diagnostic only (e.g. "Level2 · cuiyingying"); it is not displayed
//   in the game UI and is not an official heritage name. The eight keys come from
//   the eight new source filenames in alphabetical order.
// * pieces must contain exactly nine Sprite references. For levels2..9 they are
//   multi-sprites from the original new JPG: names level{level}_{key}_0..8, ordered
//   row-major from the TOP row (0,1,2 = top; 3,4,5 = middle; 6,7,8 = bottom).
//   The JigsawPiece adjacency code expects exactly this id/grid layout.
// * For Level1 (index0) pieces are the original wukong slices and resultSprite is
//   original wk.png; the legacy JigsawManager.piecesSprites/resultSprite fields stay
//   intact on the scene for backward compatibility and no-argument StartLevel calls.
// * resultSprite is the full artwork used for the 600x600 preview, result panel and
//   (via aspect ratio) for choosing the per-piece width. For new levels it points
//   at derived Level/Results/Level{N}_{key}_result.jpg (max edge1024), not a tenth
//   puzzle slice. Do not add resultSprite to pieces; the count must stay nine.
// * Do not reorder entries: GuessLevelController.OpenLevel(levelIndex) indexes this
//   array directly and the nine Button.onClick IntArguments are0..8.
// * Empty/null entries fall back to the old single-jigsaw behavior in
//   GuessLevelController. A partially filled pieces array is not used: manager logs
//   an error and StartLevel returns without starting, preventing wrong-level merges.
// * Do not rename the public fields without updating the serialized02_Guess scene
//   and the reflection-based PlayMode smoke test (it verifies all nine entries).
// * Copy/authoring ownership: the eight source JPGs were supplied by the user in
//   Assets/Prefabs/Level; no remote upload or content change is performed here.
[Serializable]
public class JigsawLevelData
{
    public string levelName;
    public Sprite[] pieces;
    public Sprite resultSprite;
}

// Stage-9 verification and hand-off checklist (no runtime effect):
// 1. Open Assets/Prefabs/Level in the Project window; the eight original JPGs now
//    show nine sub-sprites each (expand the asset): level2_cuiyingying_0..8,
//    level3_fanwang_0..8, level4_longshouju_0..8, level5_muguiying_0..8,
//    level6_qilingsongzi_0..8, level7_yangren_0..8, level8_yangzongbao_0..8,
//    level9_zhouyu_0..8. Their TextureImporter is Sprite(Multiple), PPU60.
// 2. Open Assets/Prefabs/Level/Results; eight derived full preview JPGs are imported
//    as Sprite(Single): Level2_cuiyingying_result.jpg ... Level9_zhouyu_result.jpg.
//    They are used only by preview/result; they are not counted as puzzle pieces.
// 3. Open Assets/Scenes/02_Guess.unity in Unity GUI, enter Play Mode. The level
//    selection shows 5 badges on the first row and 4 centered on the second row:
//    第一关 through 第九关 (badge text is baked in the sprites; TMP placeholders are
//    hidden for the cloned ninth button to avoid missing CJK glyph warnings).
// 4. Clicking Level2 (cuiyingying) shows the full portrait during the original five
//    second preview/countdown, then nine scattered pieces; the Console is clean.
//    Actual GUI evidence from this run: Docs/logs/stage9-level2-runtime-preview.webp
//    and stage9-level2-runtime-pieces.webp. No claim is made that every one of the
//    eight images was manually clicked in the GUI; all nine callbacks were executed
//    by the PlayMode smoke test below.
// 5. PlayMode test GuessScene_AllNineLevelButtons_UseTheirOwnNinePieceJigsawAndPreview
//    loads the saved scene, reads jigsawLevels reflectively, clicks each button,
//    checks activePieces/activeResultSprite/preview.sprite and calls InitJigsaw to
//    inspect nine instantiated pieces (pieceId0..8, gridSize3, correct sprites).
//    It runs in batch/Editor only: no Android device, touch drag or latency claim.
// 6. Regression: existing tests still cover Start/AR navigation, Assessment export,
//    legacy scene links and Windows webcam preview. New feature does not touch
//    Build Settings order, AR, data JSON, scoring or voice/music.
// 7. Source dimensions vary: portrait 3072x4096 (fanwang/zhouyu), 2189x3945,
//    2223x4022, small portraits192x256/197x256, and wide longshouju256x192. The
//    aspect-aware piece width logic is intentional so these source shapes are kept
//    in the assembled picture. Do not force all pieces back to200x200; that would
//    squash figures. The height remains200 like the first-level design.
// 8. If someone later needs to rename slice sprites, update builder prefix rules
//    and test prefix assertions together; otherwise AssetDatabase may return old
//    slice objects and wrong-level pieces. Always rerun the builder, not hand-edit
//    the serialized arrays partially.
// 9. If a result Sprite is missing, StartLevel may still run with piece art but the
//    preview/final full image fallback uses old resultSprite (wk) which is wrong for
//    another level. Builder throws on missing results and PlayMode asserts nonnull
//    resultSprite per level, so keep both checks when modifying the pipeline.
// 10. BuildStage9ApkBatch is the Android packaging entry (0.9.0/code10). Android
//     real-device drag/snap correctness remains unverified and must be reported so.
// 11. The Level9 badge is new derived artwork from Level8's parchment/pattern
//     (Level9.png), not original museum material; its provenance is documented
//     in Stage9 docs. The eight puzzle source photos were user-supplied and are
//     left pixel-identical; only .meta import settings were changed.
// 12. Temporary auto-demo driver used for GUI screenshots was removed from Assets;
//     no debug trigger or environment hook remains in the shipped project.
