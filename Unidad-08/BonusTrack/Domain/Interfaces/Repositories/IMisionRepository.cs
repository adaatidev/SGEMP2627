using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Domain.Interfaces.Repositories {
    public interface IMisionRepository {
        public List<Mision> GetMisiones();
        public Mision GetMisionPorId(int idMision);
    }
}
