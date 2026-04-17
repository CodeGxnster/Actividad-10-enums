
using enumsEstados;
using System;
using System.Collections.Generic;

namespace actividad10 {
  
  public class Program {
    
    static List<Solicitud> solicitudes =  new List<Solicitud>();

    public static void registrarSolicitud() {
      string[] instrucciones = new String[2] { "nombre", "descripcion"};
      
      foreach (string instruccion in instrucciones) {

        Console.WriteLine($"---------------------");
        Console.WriteLine($"Ingrese el {instruccion}:");
        Console.WriteLine($"---------------------");
        instrucciones[instrucciones.IndexOf(instruccion)] = Console.ReadLine();

      }

      Solicitud nuevaSolicitud = new Solicitud(new Random().Next(1, 100), instrucciones[0], instrucciones[1], EstadosSolicitud.PENDIENTE);
      solicitudes.Add(nuevaSolicitud);

      Console.WriteLine($"-----------------------------");
      Console.WriteLine($"La solicitud ha sido agregada");
      Console.WriteLine($"-----------------------------");
      nuevaSolicitud.mostrarSolicitud();

    }

    public static bool mostrarSolicitudes() {

        if (solicitudes.Count > 0) {
           foreach (Solicitud solicitud in solicitudes){
             Console.WriteLine("\n");
             solicitud.mostrarSolicitud();
             Console.WriteLine("\n");
           }
           return true; 
        }

      Console.WriteLine($"------------------------------");
      Console.WriteLine($"No hay solicitudes registradas");
      Console.WriteLine($"------------------------------");

      return false;
    }

    public static void cambiarEstado() {

        if (mostrarSolicitudes()) {

          Console.WriteLine($"------------------------");
          Console.WriteLine($"Ingrese el identificador");
          Console.WriteLine($"------------------------");
          
          int id = int.Parse(Console.ReadLine().Trim());

          foreach (Solicitud solicitud in solicitudes) {

            if(solicitud.Id == id) {

              Console.WriteLine($"---------------------------------------------------------");
              Console.WriteLine($"1 > PENDIENTE 2 > EN PROCESO 3 > COMPLETADO 4 > CANCELADO");
              Console.WriteLine($"---------------------------------------------------------");
              string entrada = Console.ReadLine();

              switch (entrada.Trim()) {
                case "1": 
                  solicitud.Estado = EstadosSolicitud.PENDIENTE; 
                  break;

                case "2": 
                  solicitud.Estado = EstadosSolicitud.EN_PROCESO; 
                  break;

                case "3": 
                  solicitud.Estado = EstadosSolicitud.COMPLETADO; 
                  break;

                case "4": 
                  solicitud.Estado = EstadosSolicitud.CANCELADO; 
                  break;

                default:
                  Console.WriteLine($"------------------------");
                  Console.WriteLine($"| Opción no encontrada |");
                  Console.WriteLine($"------------------------");
                  return;

              }
              solicitud.mostrarSolicitud();
              return;
            } 
          }

          Console.WriteLine($"--------------------------");
          Console.WriteLine($"| Solicitud no encontrada |");
          Console.WriteLine($"--------------------------");
        } 


        return;
    }

    public static void buscarSolicitud() {


        Console.WriteLine($"------------------------");
        Console.WriteLine($"Ingrese el identificador");
        Console.WriteLine($"------------------------");

        int id = int.Parse(Console.ReadLine().Trim());

        foreach (Solicitud solicitud in solicitudes) {

          if(solicitud.Id == id) {
            solicitud.mostrarSolicitud();
            return;
          }
        }
        Console.WriteLine($"--------------------------");
        Console.WriteLine($"| Solicitud no encontrada |");
        Console.WriteLine($"--------------------------");
      }
    public static void Main(string[] args){

      while (true) {

        Console.WriteLine($"------------------------------------------");
        Console.WriteLine($"[ 1 ] Registrar nueva solicitud          |");
        Console.WriteLine($"[ 2 ] Mostrar solicitudes registradas    |");
        Console.WriteLine($"[ 3 ] Cambiar estado de solicitud        |");
        Console.WriteLine($"[ 4 ] Buscar solicitud por identificador |");
        Console.WriteLine($"------------------------------------------");

        string entrada = Console.ReadLine();

      
        switch (entrada.Trim()) {
          case "1": 
            registrarSolicitud();
            break;

          case "2": 
            mostrarSolicitudes();
            break;

          case "3": 
            cambiarEstado();
            break;

          case "4": 
            buscarSolicitud();
            break;

          default:
            Console.WriteLine($"------------------------");
            Console.WriteLine($"| Opción no encontrada |");
            Console.WriteLine($"------------------------");
            break;
        }
      }   

    }

  }


  class Solicitud {
    public int Id { get; set; }  
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public EstadosSolicitud Estado { get; set; }

    public Solicitud(int id, string nombre, string descripcion, EstadosSolicitud estado) {

      Id = id; 
      Nombre = nombre; 
      Descripcion = descripcion;
      Estado = estado; 

    }
    
    public void mostrarSolicitud() {

      Console.WriteLine($"---------------------------------");
      Console.WriteLine($"Identificador: {this.Id}        |");
      Console.WriteLine($"Cliente: {this.Nombre}          |");
      Console.WriteLine($"Descripción: {this.Descripcion} |");
      Console.WriteLine($"Estado: {this.Estado}           |");
      Console.WriteLine($"---------------------------------");

    }
  }

}

