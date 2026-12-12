using System.Globalization;
using AutoHandel.Presentation.Resources.Strings;
using AutoHandel.Presentation.ViewModels.Base;

namespace AutoHandel.Presentation.Helpers;

/// <summary>
/// Value → Polish text for list columns and filters. Code lists are enums in Domain; their labels live in
/// AppResources under the key "EnumName + MemberName" (e.g. PurchaseSourceTypeAuction), never in C#.
/// </summary>
public static class DisplayText
{
    /// <summary>Shown instead of a PESEL: the list never decrypts it (ADR-018), it only knows one is stored.</summary>
    public const string MaskedPesel = "•••••••••••";

    public static string? Enum(object? value) =>
        value is Enum member
            ? AppResources.ResourceManager.GetString(member.GetType().Name + member, AppResources.Culture) ?? member.ToString()
            : null;

    public static string? YesNo(object? value) => value is bool flag ? (flag ? AppResources.CommonYes : AppResources.CommonNo) : null;

    /// <summary>NIP is stored as 10 digits and shown as 123-456-32-18 (the form printed on invoices).</summary>
    public static string? Nip(object? value) =>
        value is string { Length: 10 } nip ? $"{nip[..3]}-{nip[3..6]}-{nip[6..8]}-{nip[8..]}" : value as string;

    public static string? Pesel(object? hasPesel) => hasPesel is true ? MaskedPesel : null;

    /// <summary>Filter options for an enum: "Wszystkie" first, then every value (sent to the query as its number).</summary>
    public static IReadOnlyList<FilterOption> EnumOptions<TEnum>()
        where TEnum : struct, Enum =>
        [
            new(null, AppResources.ListFilterAll),
            .. System.Enum.GetValues<TEnum>().Select(v =>
                new FilterOption(Convert.ToByte(v, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture), Enum(v)!)),
        ];

    /// <summary>Filter options for a yes/no column.</summary>
    public static IReadOnlyList<FilterOption> YesNoOptions() =>
    [
        new(null, AppResources.ListFilterAll),
        new(bool.TrueString, AppResources.CommonYes),
        new(bool.FalseString, AppResources.CommonNo),
    ];
}
