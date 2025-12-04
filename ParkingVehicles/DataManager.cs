using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System;
using System.Data;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ParkingVehicles
{
    internal class DataManager
    {
        public List<Vehiculos> llistarVehicles()
        {
            var db = new ParkingEntities();
            var vehicles = db.Vehiculos.ToList();

            return vehicles;
        }

        public static void carregarCmbTipos(ComboBox cmb)
        {
            using (var db = new ParkingEntities())
            {
                var tipus = db.TiposVehiculo.ToList();

                cmb.DataSource = tipus;
                cmb.DisplayMember = "Nombre"; // el que es mostra
                cmb.ValueMember = "Id";
            }
        }

        public static bool afegirVehicle(string mat, string marca, string mod, int idTipo)
        {
            bool ok = false;

            using(var db = new ParkingEntities())
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    bool existeix = db.Vehiculos.Any(v => v.Matricula == mat);

                    if (!existeix)
                    {
                        var nouVehicle = new Vehiculos
                        {
                            Matricula = mat,
                            Marca = marca,
                            Modelo = mod,
                            TipoVehiculoId = idTipo,
                        };

                        db.Vehiculos.Add(nouVehicle);
                        db.SaveChanges();

                        transaction.Commit();
                        ok = true;
                    }
                    else
                    {
                        transaction.Rollback();
                    }
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    ok = false;
                }
            }

            return ok;
        }

        public static bool editarVehicle(int id, string mat, string marca, string mod, int idTipo)
        {
            bool ok = false;
            using (var db = new ParkingEntities())
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    bool existeix = db.Vehiculos.Any(v => v.Matricula == mat && v.Id != id);

                    if (!existeix)
                    {
                        var v = db.Vehiculos.Find(id);

                        v.Matricula = mat;
                        v.Marca = marca;
                        v.Modelo = mod;
                        v.TipoVehiculoId = idTipo;

                        db.SaveChanges();
                        transaction.Commit();
                        ok = true;
                    }
                    else
                    {
                        transaction.Rollback();

                    }
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    ok = false;
                }
            }

            return ok;
        }

        public static bool eliminarVehicle(int id)
        {
            bool ok = false;

            using (var db = new ParkingEntities())
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var v = db.Vehiculos.Find(id);

                    db.Vehiculos.Remove(v);
                    db.SaveChanges();

                    transaction.Commit();
                    ok = true;

                }
                catch (Exception)
                {
                    transaction.Rollback();
                    ok = false;
                }
            }


            return ok;
        }

        public List<TiposVehiculo> llistarTipus()
        {
            var db = new ParkingEntities();
            var tipus = db.TiposVehiculo.ToList();

            return tipus;
        }

        public static bool afegirTipus(string nom, decimal tarifa)
        {
            bool ok = false;

            using (var db = new ParkingEntities())
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var nouTipus = new TiposVehiculo
                    {
                        Nombre = nom,
                        TarifaHora = tarifa,
                    };

                    db.TiposVehiculo.Add(nouTipus);
                    db.SaveChanges();

                    transaction.Commit();
                    ok = true;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    ok = false;
                }
            }

            return ok;
        }

        public static bool editarTipus(int id, string nom, decimal tarifa)
        {
            bool ok = false;
            using (var db = new ParkingEntities())
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var tipo = db.TiposVehiculo.Find(id);

                    if (tipo != null)
                    {
                        tipo.Nombre = nom;
                        tipo.TarifaHora = tarifa;

                        db.SaveChanges();
                        transaction.Commit();
                        ok = true;
                    }
                    else
                    {
                        transaction.Rollback();
                    }
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    ok = false;
                }
            }


            return ok;
        }

        public static bool eliminarTipus(int id)
        {
            bool ok = false;

            using (var db = new ParkingEntities())
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var tipus = db.TiposVehiculo.Find(id);

                    if (tipus != null)
                    {
                        bool teVehicles = db.Vehiculos.Any(v => v.TipoVehiculoId == id);

                        if (!teVehicles)
                        {
                            db.TiposVehiculo.Remove(tipus);
                            db.SaveChanges();

                            transaction.Commit();
                            ok = true;
                        }
                        else
                        {
                            transaction.Rollback();
                        }
                    }
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    ok = false;
                }
            }


            return ok;
        }
    }
}
