using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Documents_Sabirzyanova.Interfaces;
using Documents_Sabirzyanova.Models;
using Documents_Sabirzyanova.Classes.Common;

namespace Documents_Sabirzyanova.Classes
{
    public class DocumentContext : Document, IDocument
    {
        public List<DocumentContext> AllDocuments()
        {
            List<DocumentContext> allDocuments = new List<DocumentContext>();
            OleDbConnection connection = DBConnection.Connection();
            OleDbDataReader dataDocuments = DBConnection.Query("SELECT * FROM [Документы]", connection);
            while (dataDocuments.Read())
            {
                allDocuments.Add(new DocumentContext()
                {
                    Id = dataDocuments.GetInt32(0),
                    Src = dataDocuments.GetString(1),
                    Name = dataDocuments.GetString(2),
                    User = dataDocuments.GetString(3),
                    IdDocument = dataDocuments.GetInt32(4),
                    Date = dataDocuments.GetString(5),
                    Status = dataDocuments.GetInt32(6),
                    Direction = dataDocuments.GetString(7)
                });
            }
            DBConnection.CloseConnection(connection);
            return allDocuments;
        }
        public void Save(bool Update = false)
        {
            if (Update)
            {
                OleDbConnection connection = DBConnection.Connection();
                DBConnection.Query("UPDATE [Документы] " +
                                   "SET " +
                                   $"[Изображение] = '{this.Src}', " +
                                   $"[Наименование] = '{this.Name}', " +
                                   $"[Ответственный] = '{this.User}', " +
                                   $"[Код документа] = {this.IdDocument}, " +
                                   $"[Дата поступления] = '{this.Date}', " +
                                   $"[Статус] = {this.Status}, " +
                                   $"[Направление] = '{this.Direction}' " +
                                   $"WHERE [Код] = {this.Id}", connection);
                DBConnection.CloseConnection(connection);
            }
            else
            {
                OleDbConnection connection = DBConnection.Connection();
                DBConnection.Query("INSERT INTO " +
                                   "[Документы]" +
                                   "([Изображение], " +
                                   "[Наименование], " +
                                   "[Ответственный], " +
                                   "[Код документа], " +
                                   "[Дата поступления], " +
                                   "[Статус], " +
                                   "[Направление]) " +
                                   "VALUES (" +
                                   $"'{this.Src}', " +
                                   $"'{this.Name}', " +
                                   $"'{this.User}', " +
                                   $"{this.IdDocument}, " +
                                   $"'{this.Date}', " +
                                   $"{this.Status}, " +
                                   $"'{this.Direction}')", connection);
                DBConnection.CloseConnection(connection);
            }
        }
        public void Delete()
        {
            OleDbConnection connection = DBConnection.Connection();
            DBConnection.Query($"DELETE FROM [Документы] WHERE [Код] = {this.Id}", connection);
            DBConnection.CloseConnection(connection);
        }
    }
}
