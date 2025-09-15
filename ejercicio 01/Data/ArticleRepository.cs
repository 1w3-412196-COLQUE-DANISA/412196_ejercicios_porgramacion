using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Practica01.Domain;

namespace Practica01.Data
{
    public class ArticleRepository : IArticleRepository
    {
        public bool Delete(int id)

        {
            List<ParametroSP> param = new List<ParametroSP>()
            {
                new ParametroSP()
                {
                    Name = "@id_articulo",
                    Valor = id
                }
            };

            var dt = DataHelper.GetInstance().ExecuteSPQuery("SP_REGISTRAR_BAJA_ARTICULO", param);

            return dt != null;
        }

        public List<Article> GetAll()
        {
            List<Article> list = new List<Article>();  
            //
            var dt= DataHelper.GetInstance().ExecuteSPQuery("SP_RECUPERAR_ARTICULOS");
            
            foreach (DataRow row in dt.Rows)
            {
                Article a = new Article();
                a.Id = (int)row["id_articulo"];
                a.Nombre = (string)row["nombre"];
                a.Stock = (int)row["stock"];
                a.PrecioUnitario = (double)row["precio"];
                
                list.Add(a); 
            }
            return list;

        }

        public Article GetById(int id)
        {
            List<ParametroSP> param = new List<ParametroSP>()
            {
                new ParametroSP()
                {
                    Name = "@codigo",
                    Valor = id
                }
            };
            var dt = DataHelper.GetInstance().ExecuteSPQuery("SP_RECUPERAR_PRODUCTO_POR_CODIGO", param);

            if (dt != null && dt.Rows.Count > 0)
            {
                Article A = new Article()
                {
                    Id = (int)dt.Rows[0]["id_articulo"],
                    Nombre = (string)dt.Rows[0]["nombre"],
                    PrecioUnitario = (double)dt.Rows[0]["precio"],
                    Stock = (int)dt.Rows[0]["stock"],
                  
                };

                return A;
            }
            return null; ;
        }

        public bool Save(Article article)
        {
            throw new NotImplementedException();
        }
    }
}
