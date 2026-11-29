using System;

namespace OfficeEmpire.Intranet.Models
{
    public class Attachment
    {
        public int Id { get; set; }                 // Unikalny identyfikator pliku
        public string FileName { get; set; }        // Nazwa pliku
        public string FilePath { get; set; }        // Ścieżka zapisu na serwerze
        public string FileType { get; set; }        // Typ MIME (np. application/pdf)
        public string UploadedBy { get; set; }      // Nazwa lub email osoby, która dodała
        public DateTime UploadDate { get; set; }    // Data dodania
    }
}
