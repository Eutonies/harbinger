using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.Domain.Util;

public static partial class CollectionExtensions
{

    public static Option<TVal> GetOption<TKey, TVal>(this IReadOnlyDictionary<TKey, TVal> inp, TKey key) where TKey : notnull =>
        inp.ContainsKey(key) ? Option.From(inp[key]) : Option.None<TVal>();

    public static Option<TVal> Get<TKey, TVal>(this IReadOnlyDictionary<TKey, Option<TVal>> inp, TKey key) where TKey : notnull =>
        inp.ContainsKey(key) ? inp[key] : Option.None<TVal>();

    public static Option<TVal> FlatGet<TKey, TVal>(this IReadOnlyDictionary<TKey, TVal> inp, Option<TKey> key) where TKey : notnull => key switch
    {
        Some<TKey> sum => inp.GetOption(sum.Value),
        _ => Option.None<TVal>()
    };





    public static IReadOnlyDictionary<TKey, TVal> ToDictionaryOpt<TIn, TKey, TVal>(
        this IEnumerable<TIn> input,
        Func<TIn, Option<TKey>> keyer,
        Func<IReadOnlyCollection<TIn>, TVal> transformer) where TKey : notnull => input
            .Select(inp => (Input: inp, KeyOpt: keyer(inp)))
            .Where(_ => _.KeyOpt.HasValue)
            .GroupBy(_ => _.KeyOpt.Get)
            .ToDictionarySafe(
               grp => grp.Key,
               grp => grp.Select(_ => _.Input)
                         .ToReadOnly()
                         .Pipe(transformer)
            );

    public static IReadOnlyDictionary<TKey, TIn> ToDictionaryOpt<TIn, TKey>(
        this IEnumerable<TIn> input,
        Func<TIn, Option<TKey>> keyer)
            where TKey : notnull => input.ToDictionaryOpt(keyer, transformer: _ => _.First());



    public static IReadOnlyDictionary<TKey, TVal> With<TKey, TVal>(
        this IReadOnlyDictionary<TKey, TVal> inp,
        params IEnumerable<(TKey Key, Option<TVal> Value)> toAdd
        ) where TKey : notnull where TVal : notnull =>
        toAdd.WhereMap(_ => _.Value, (pa, val) => (pa.Key, val))
            .Pipe(coll => inp.With(coll));

    public static IReadOnlyDictionary<TKey, TValue> ToDictionarySafe<TIn, TKey, TValue>(
    this IEnumerable<TIn> inp,
    Func<TIn, TKey> keyer,
    Func<TIn, TValue> valuer) where TKey : notnull => inp
        .Select(_ => (Key: keyer(_), Value: valuer(_)))
        .GroupBy(_ => _.Key)
        .ToDictionary(_ => _.Key, _ => _.First().Value);

    public static IReadOnlyDictionary<TKey, TIn> ToDictionarySafe<TIn, TKey>(
        this IEnumerable<TIn> inp,
        Func<TIn, TKey> keyer
        ) where TKey : notnull => inp.ToDictionarySafe(keyer, _ => _);


    public static IReadOnlyDictionary<TKey, IGrouping<TKey, TIn>> GroupAndToDictionary<TIn, TKey>(
        this IEnumerable<TIn> ents,
        Func<TIn, TKey> groupBy)
        where TKey : notnull => ents
            .GroupBy(groupBy)
            .ToDictionarySafe(_ => _.Key);

    public static IReadOnlyDictionary<TKey, TVal> GroupAndToDictionary<TIn, TKey, TVal>(
        this IEnumerable<TIn> ents,
        Func<TIn, TKey> groupBy,
        Func<IGrouping<TKey, TIn>, TVal> valuer)
        where TKey : notnull => ents
            .GroupBy(groupBy)
            .ToDictionarySafe(_ => _.Key, valuer);

    public static IReadOnlyDictionary<TKey, TVal> With<TKey, TVal>(
        this IReadOnlyDictionary<TKey, TVal> inp,
        params IEnumerable<(TKey Key, TVal Value)> toAdd
        ) where TKey : notnull
    {
        var keysInAddees = toAdd
            .Select(_ => _.Key)
            .ToHashSet();
        var returnee = inp
            .WhereNot(_ => keysInAddees.Contains(_.Key))
            .Concat(toAdd.Select(_ => new KeyValuePair<TKey, TVal>(_.Key, _.Value)))
            .ToDictionarySafe(_ => _.Key, _ => _.Value);
        return returnee;
    }


}
