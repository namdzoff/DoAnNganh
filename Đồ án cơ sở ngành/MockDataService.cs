using System.Collections.Generic;

namespace Đồ_án_cơ_sở_ngành
{
    public class MockDataService : IDataService
    {
        public List<StockItem> GetStockList()
        {
            return new List<StockItem>
    {
        new StockItem{ Name="Paracetamol 500mg", Code="TH001", Unit="Viên nén", Qty=350 },
        new StockItem{ Name="Vitamin C 1000mg",  Code="TH002", Unit="Viên sủi", Qty=120 },
        new StockItem{ Name="Nước muối sinh lý", Code="TH003", Unit="Chai 500ml", Qty=85  },
        new StockItem{ Name="Khẩu trang y tế",   Code="VT001", Unit="Hộp 50 cái", Qty=200 },
        new StockItem{ Name="Găng tay y tế",     Code="VT002", Unit="Hộp 100 cái", Qty=75  },
    };
        }
    }
}

