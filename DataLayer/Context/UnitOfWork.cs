using Accounting.DataLayer.Services;
using DataLayer;

using System;
using System.Data.Entity.Validation;
using System.Diagnostics;

namespace Accounting.DataLayer.Context
{
    public class UnitOfWork : IDisposable
    {
        private AnbarDari_DBEntities _db;

        private GenericRepository<TUser> _UserRepository;
        private GenericRepository<TNero> _NeroRepository;
        private GenericRepository<TAnbar> _AnbarRepository;

        public UnitOfWork()
        {
            _db = new AnbarDari_DBEntities();
            _db.Database.Log = sql => Debug.WriteLine(sql); // لاگ کردن کوئری‌ها
        }

        public GenericRepository<TUser> UserRepository
        {
            get
            {
                if (_UserRepository == null)
                {
                    _UserRepository = new GenericRepository<TUser>(_db);
                }
                return _UserRepository;
            }
        }
        public GenericRepository<TNero> TNeroRepository
        {
            get
            {
                if (_NeroRepository == null)
                {
                    _NeroRepository = new GenericRepository<TNero>(_db);
                }
                return _NeroRepository;
            }
        }
        public GenericRepository<TAnbar> AnbarRepository
        {
            get
            {
                if (_AnbarRepository == null)
                {
                    _AnbarRepository = new GenericRepository<TAnbar>(_db);
                }
                return _AnbarRepository;
            }
        }


        public void Save()
        {
                _db.SaveChanges();
        }

        public void Dispose()
        {
            _db?.Dispose();
        }
    }
}