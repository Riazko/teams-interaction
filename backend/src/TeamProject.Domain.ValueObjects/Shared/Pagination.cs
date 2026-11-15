namespace TeamProject.Domain.ValueObjects.Shared
{
    /// <summary>
    /// Запрос заданной страницы из массива сущностей, разбитых на страницы заданного размера
    /// </summary>
    /// <param name="PageNumber"></param>
    /// <param name="PageSize"></param>
    public record Pagination(int PageNumber, int PageSize)
    {
        //public void SetPageSize(int pageSize)
        //{
        //    Size = pageSize;
        //}

        //public void SetPageNumber(int pageNumber)
        //{
        //    Page = pageNumber;
        //}

        //public static Pagination Create(Action<Pagination> configure)
        //{
        //    var pagination = new Pagination();

        //    configure.Invoke(pagination);

        //    return pagination;
        //}

        public int Skip => (PageNumber - 1) * PageSize;
    }
}
