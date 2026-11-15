namespace TeamProject.Domain.ValueObjects.Showcase
{
    /// <summary>
    /// Тип витрины лучших проектов
    /// </summary>
    [Flags]
    public enum ShowcaseType
    {
        /// <summary>
        /// Нигде не опубликовано
        /// </summary>
        None = 0,

        /// <summary>
        /// Опубликовано на витрине лучших проектов ОП
        /// </summary>
        EducationalProgramShowcase = 1,

        /// <summary>
        /// Опубликовано на витрине лучших проектов ЦК
        /// </summary>
        DigitalChairShowcase = 2,

        /// <summary>
        /// Опубликовано на витрине лучших проектов УрФУ
        /// </summary>
        UnivercityShowcase = 4,

        /// <summary>
        /// Опубликовано на витрине примеров лучших проектов
        /// </summary>
        ExamplesShowcase = 8,

        /// <summary>
        /// Опубликовано на витрине проектов для студентов
        /// </summary>
        ForStudentsShowcase = 16,
    }

    //[TestClass]
    //public class MaterialsTests
    //{
    //    [TestMethod]
    //    public void Contains_wroks_as_expected()
    //    {
    //        var filter = Materials.all;
    //        Assert.IsTrue(filter.Contains(Material.metal));
    //    }
    //}

    //public static class Extensions
    //{
    //    public static bool Contains(this Materials filter, Material material)
    //    {
    //        var valueToFilter = (Materials)(int)(material);
    //        return filter.HasFlag(valueToFilter);
    //    }
    //}

    //public enum Material
    //{
    //    wood = 1,
    //    metal = 2,
    //    plastic = 4
    //}

    //[Flags]
    //public enum Materials
    //{
    //    none = 0,
    //    wood = 1,
    //    metal = 2,
    //    plastic = 4,
    //    all = 7
    //}
}
