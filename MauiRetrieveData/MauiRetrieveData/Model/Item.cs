using SQLite;

namespace MauiRetrieveData.Model
{
    public class Item
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        public string ItemID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
