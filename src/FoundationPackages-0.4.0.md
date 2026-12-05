# AIKernel 0.4.0 foundation packages

AIKernel.Enums, AIKernel.Dtos and AIKernel.Abstractions target .NET 11. The DTO package depends on Enums. Abstractions depends on both. All three dependencies and the assembly and file versions belong to the 0.4.0 release.

## Migration from 0.3.x

A .NET 10 transition release in the 0.3.x line will first mark the old interface obsolete. After the migration period, rebuild on .NET 11 for the 0.4.0 contract. Publication dates are pending.

The 0.4.0 VFS contract follows the development interface. Provider and Kernel session factories return `Task<IVfsSession>`. The 0.3.x factories returned `Task<IVfsSessionHandle>`. This is a binary and source breaking change. Update factory implementations and callers together, implement the operations of the composite session under the provider's authorization policy, and rebuild. A read-only provider must continue refusing writes. Consumers that require the old handle can remain on 0.3.x.

## 0.3.x からの移行

先に.NET 10の0.3.x移行版で旧契約にObsolete属性を付けます。移行案内期間を経て、0.4.0を利用する際に.NET 11で再ビルドしてください。日程は未定です。

0.4.0 では Provider と Kernel のセッション生成の戻り型が `Task<IVfsSessionHandle>` から `Task<IVfsSession>` に変わります。バイナリ互換性とソース互換性に影響します。Provider と呼び出し側を同時に更新して再ビルドし、権限外の操作が引き続き拒否されることを確認してください。旧契約を使う場合は公開済みの 0.3.x を利用できます。
