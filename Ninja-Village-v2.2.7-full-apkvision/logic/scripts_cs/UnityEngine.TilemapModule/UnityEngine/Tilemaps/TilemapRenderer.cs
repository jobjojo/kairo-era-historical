using UnityEngine.Bindings;

namespace UnityEngine.Tilemaps;

[NativeHeader("Modules/Grid/Public/GridMarshalling.h")]
[NativeHeader("Modules/Tilemap/Public/TilemapMarshalling.h")]
[NativeType(Header = "Modules/Tilemap/Public/TilemapRenderer.h")]
[RequireComponent(typeof(Tilemap))]
[NativeHeader("Modules/Tilemap/TilemapRendererJobs.h")]
public sealed class TilemapRenderer : Renderer
{
}
