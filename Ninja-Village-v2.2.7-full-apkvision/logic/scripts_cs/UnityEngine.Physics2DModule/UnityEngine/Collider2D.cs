using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[RequireComponent(typeof(Transform))]
[RequiredByNativeCode(Optional = true)]
[NativeHeader("Modules/Physics2D/Public/Collider2D.h")]
public class Collider2D : Behaviour
{
}
