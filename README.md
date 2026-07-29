# TV2 — Basic Math

Thư viện toán cơ bản tách 2 lớp: **Engine** (tính toán thuần, ném exception) và
**Service** (điều phối, trả `MathResult<T>`, không ném exception cho input sai).

## Cấu trúc

```
BasicMath/
├── BasicMath.sln
├── src/BasicMath.Core/
│   ├── Abstractions/       IBasicMathEngine, IBasicMathService
│   ├── Engine/             BasicMathEngine
│   ├── Services/           BasicMathService
│   ├── Validation/         MathGuard  (toàn bộ rule validation)
│   ├── Models/             MathResult<T>
│   ├── Exceptions/         MathValidationException, MathErrorCodes
│   ├── Enums/              AngleUnit, MathOperation
│   └── DependencyInjection/ServiceCollectionExtensions
└── tests/BasicMath.Core.Tests/
    ├── BasicMathEngineTests.cs
    ├── BasicMathServiceTests.cs
    └── MathGuardTests.cs
```

## Phân tầng

| Lớp | Trách nhiệm | Lỗi input |
|---|---|---|
| `MathGuard` | Chứa mọi rule validation, dùng chung | ném `MathValidationException` |
| `BasicMathEngine` | validate → tính → validate kết quả | ném `MathValidationException` |
| `BasicMathService` | bọc engine, dispatch theo `MathOperation` | trả `MathResult.Fail(...)` |

## Rule validation

| Phép toán | Ràng buộc | Error code |
|---|---|---|
| tất cả | input phải hữu hạn (không NaN / ±∞) | `MATH_NOT_FINITE` |
| tất cả | kết quả phải hữu hạn (chống tràn số) | `MATH_OVERFLOW` |
| `Divide` | `b != 0` | `MATH_DIVIDE_BY_ZERO` |
| `Tan` | không nằm tại `π/2 + kπ` (dung sai `1e-10`) | `MATH_UNDEFINED` |
| `Log` | `value > 0` | `MATH_OUT_OF_DOMAIN` |
| `Log` | `base > 0` và `base != 1` | `MATH_OUT_OF_DOMAIN` / `MATH_UNDEFINED` |
| `Pow` | không cho `0^(số âm)` | `MATH_UNDEFINED` |
| `Pow` | cơ số âm ⇒ số mũ phải nguyên | `MATH_OUT_OF_DOMAIN` |
| `Sqrt` | `value >= 0` | `MATH_OUT_OF_DOMAIN` |

## Sử dụng

```csharp
// Đăng ký DI
services.AddBasicMath();

// Dùng service (không cần try/catch)
var result = _mathService.Divide(10, 0);
if (result.IsFailure)
{
    Console.WriteLine($"{result.Code}: {result.Error}");   // MATH_DIVIDE_BY_ZERO: ...
}

// Trig hỗ trợ độ hoặc radian
_mathService.Sin(30, AngleUnit.Degree).Value;   // 0.5
_mathService.Log(8, logBase: 2).Value;          // 3
_mathService.Pow(2, 10).Value;                  // 1024

// Dispatch động (hữu ích cho API/CLI)
_mathService.Calculate(MathOperation.Divide, 10, 4);   // Ok(2.5)
```

## Chạy test

```bash
dotnet restore
dotnet build
dotnet test
```

Kèm coverage:

```bash
dotnet test --collect:"XPlat Code Coverage"
```
