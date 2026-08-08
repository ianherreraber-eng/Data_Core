using System;

namespace DataCore.Models
{
    public readonly struct RegistroDatos
    {
        public int Id { get; }
        public long HashValidacion { get; }
        public int PesoBytes { get; }

        public RegistroDatos(int id, long hash, int pesoBytes)
        {
            if (pesoBytes <= 0)
                throw new ArgumentException("PesoBytes debe ser mayor a 0. Un registro no puede tener tamaño nulo o negativo.", nameof(pesoBytes));

            Id = id;
            HashValidacion = hash;
            PesoBytes = pesoBytes;
        }
    }
}