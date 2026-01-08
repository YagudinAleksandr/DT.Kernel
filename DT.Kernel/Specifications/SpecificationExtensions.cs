namespace DT.Kernel
{
    /// <summary>
    /// Расширения для спецификаций
    /// </summary>
    public static class SpecificationExtensions
    {
        /// <summary>
        /// Расширение "И"
        /// </summary>
        /// <typeparam name="T">Тип данных</typeparam>
        /// <param name="left">Левое выражение</param>
        /// <param name="right">Правое выражение</param>
        /// <returns>Возврат спецификации</returns>
        public static ISpecification<T> And<T>(this ISpecification<T> left, ISpecification<T> right)
            => new AndSpecification<T>(left, right);

        /// <summary>
        /// Расширение "ИЛИ"
        /// </summary>
        /// <typeparam name="T">Тип данных</typeparam>
        /// <param name="left">Левое выражение</param>
        /// <param name="right">Правое выражение</param>
        /// <returns>Возврат спецификации</returns>
        public static ISpecification<T> Or<T>(this ISpecification<T> left, ISpecification<T> right)
            => new OrSpecification<T>(left, right);
    }
}
