using UnityEngine.Bindings;

namespace UnityEngine.Tilemaps;

[NativeHeader("Runtime/Graphics/SpriteFrame.h")]
[NativeType(Header = "Modules/Tilemap/Public/Tilemap.h")]
[NativeHeader("Modules/Tilemap/Public/TilemapTile.h")]
[NativeHeader("Modules/Grid/Public/Grid.h")]
[NativeHeader("Modules/Grid/Public/GridMarshalling.h")]
[NativeHeader("Modules/Tilemap/Public/TilemapMarshalling.h")]
[RequireComponent(typeof(Transform))]
public sealed class Tilemap : GridLayout
{
}
