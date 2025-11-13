using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductService.Domain.Models
{
    public class Album
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }

        public Guid ArtistId { get; set; }
        public Artist Artist { get; set; } = null!;

        public ICollection<Vinyl> Vinyls { get; set; } = new List<Vinyl>();
    }
}
