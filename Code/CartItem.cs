using System;

namespace Cafe101Website.Code
{
    [Serializable]
    public class CartItem
    {
        // Must be public PROPERTIES (not fields) \u2014 ASP.NET's DataBinder.Eval()
        // used in <%# Eval("Name") %> only reads properties via reflection,
        // not plain fields. This was the cause of the "does not contain a
        // property" runtime error on the Cart page.
        public int ItemID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal => Price * Quantity;
    }
}
