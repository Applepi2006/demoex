using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data.Entity;

namespace DemoEx.Models
{
    class ContextDb : DbContext
    {   
        public ContextDb() : base("DBConnect")
        {

        }
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<Products> Productss { get; set; }
        public DbSet<MaterialType> MaterialTypes { get; set; }
        public DbSet<Partners> Partnerss {  get; set; }
        public DbSet<PartnerProductsRequest> PartnerProductsRequests { get; set; }
    }

    public class ProductType
    {
        public int Id { get; set; }
        public string TipProdukcii { get; set; }
        public double KoefTipaProdukcii { get; set; }
    }
    public class Products
    {
        public int Id { get; set; }
        public string TipProdukcii { get; set; }
        public string NaimenovanieProdukcii { get; set; }
        public string Artikul { get; set; }
        public double MinStoimostDlyaPartnera { get; set; }
    }
    public class MaterialType
    {
        public int Id { get; set; }
        public string TipMateriala { get; set; }
        public double ProcentBraka { get; set; }
    }
    public class Partners
    {
        public int Id { get; set; }
        public string TipPartnera { get; set; }
        public string NaimenovaniePartnera { get; set; }
        public string Direktor { get; set; }
        public string ElPochtaPartnera { get; set; }
        public string TelephonPartnera { get; set; }
        public string YuridicheskiiAdresPartnera { get; set; }
        public string INN { get; set; }
        public string Reiting { get; set; }
    }
    public class PartnerProductsRequest
    {
        public int Id { get; set; }
        public string Produkciya { get; set; }
        public string NaimenovaniePartnera { get; set; }
        public int KolvoProdukcii { get; set; }
    }
}
