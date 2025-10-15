using System.Collections.Generic;

namespace Đồ_án_cơ_sở_ngành
{
    public class StockItem
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Unit { get; set; }
        public int Qty { get; set; }
    }

    public interface IDataService
    {
        List<StockItem> GetStockList();
    }
}
