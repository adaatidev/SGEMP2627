using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs;

namespace Application.UseCases.Interfaces {
    public interface IListaMisionesConMisionSeleccionadaDTOUseCase {
        /// <summary>
        /// Devuelve el DTO
        /// </summary>
        /// <param name="idMision"></param>
        /// <returns></returns>
        public ListaMisionesConMisionSeleccionadaDTO Execute(int idMision);
    }
}
