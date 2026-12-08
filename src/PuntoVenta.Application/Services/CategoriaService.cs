using PuntoVenta.Application.Interfaces;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Application.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public Task<IEnumerable<Categoria>> ObtenerTodasAsync()
            => _categoriaRepository.ObtenerTodasAsync();

        public async Task<Categoria?> ObtenerPorIdAsync(int id)
        {
            ValidarId(id);
            return await _categoriaRepository.ObtenerPorIdAsync(id);
        }

        public async Task CrearAsync(Categoria categoria)
        {
            ValidarCategoria(categoria);
            categoria.Nombre = categoria.Nombre.Trim();
            categoria.Descripcion = categoria.Descripcion?.Trim() ?? string.Empty;
            await _categoriaRepository.AddAsync(categoria);
        }

        public async Task ActualizarAsync(Categoria categoria)
        {
            ValidarCategoria(categoria);
            ValidarId(categoria.Id);

            var existente = await _categoriaRepository.ObtenerPorIdAsync(categoria.Id)
                ?? throw new InvalidOperationException("La categoría indicada no existe.");

            existente.Nombre = categoria.Nombre.Trim();
            existente.Descripcion = categoria.Descripcion?.Trim() ?? string.Empty;
            await _categoriaRepository.UpdateAsync(existente);
        }

        public async Task EliminarAsync(int id)
        {
            ValidarId(id);
            var categoria = await _categoriaRepository.ObtenerPorIdAsync(id)
                ?? throw new InvalidOperationException("La categoría indicada no existe.");

            await _categoriaRepository.DeleteAsync(categoria);
        }

        private static void ValidarCategoria(Categoria categoria)
        {
            ArgumentNullException.ThrowIfNull(categoria);
            if (string.IsNullOrWhiteSpace(categoria.Nombre))
                throw new ArgumentException("El nombre de la categoría es obligatorio.");
            if (categoria.Nombre.Trim().Length > 100)
                throw new ArgumentException("El nombre no puede superar los 100 caracteres.");
        }

        private static void ValidarId(int id)
        {
            if (id <= 0) throw new ArgumentException("El identificador debe ser mayor que cero.");
        }
    }

}
