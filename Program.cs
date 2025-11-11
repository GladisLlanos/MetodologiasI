// See https://aka.ms/new-console-template for more information
using PracticasMet;
using System.Collections;
using IComparable = PracticasMet.IComparable;

//Console.WriteLine("Comparamos numeros");
//Numero n1 = new Numero(8);
//Numero n2 = new Numero(2);
//Numero n3 = new Numero(8);
//Numero n4 = new Numero(35);


//bool resul1 = n1.SosMayor(n2); //Resultado true
//Console.WriteLine(resul1);

//bool resul2= n4.SosMenor(n2); //Retorna false
//Console.WriteLine(resul2);

//if (n1.SosIgual(n4) == true)
//{
//    Console.WriteLine("Los numeros son iguales");
//}
//else
//    Console.WriteLine("No son iguales");


////Probando el ejercicio 4 PILA Y COLA

//Icoleccionable cola = new Cola();
//Icoleccionable pila= new Pila();

//cola.Agregar(new Numero(15));
//cola.Agregar(new Numero(20));
//cola.Agregar(new Numero(5));
//cola.Agregar(new Numero(78));
//cola.Agregar(new Numero(2));

//// Agregamos elementos
//pila.Agregar(new Numero(5));
//pila.Agregar(new Numero(2));
//pila.Agregar(new Numero(8));


//// Mostramos resultados
//Console.WriteLine("Pila:");
//Console.WriteLine($"Cantidad: {pila.Cuantos()}");

//Console.WriteLine("Mínimo: "+ ((Numero)pila.Minimo()).GetValor);
//Console.WriteLine("Maximo: " + ((Numero)pila.Maximo()).GetValor);

//Console.WriteLine($"Contiene 2: {pila.Contiene(new Numero(2))}");

//Console.WriteLine("\nCola:");
//Console.WriteLine($"Cantidad: {cola.Cuantos()}");

//Console.WriteLine("Mínimo: " + ((Numero)cola.Minimo()).GetValor);
//Console.WriteLine("Maximo: " + ((Numero)cola.Maximo()).GetValor);


//Console.WriteLine($"Contiene 4: {cola.Contiene(new Numero(4))}");

//Console.WriteLine(".................Llenar Formulario...................................");

//Pila pilax = new Pila();
//Helper.Llenar(pilax, 1);
//Console.WriteLine("Minimo: " + ((Numero)pilax.Minimo()).GetValor);
//Console.WriteLine("Maximo: " + ((Numero)pilax.Maximo()).GetValor);

//Console.WriteLine("...................EJERCICIO 7.........................");
//Pila pila1= new Pila();
//Helper.Llenar(pila1,1 );

//Cola cola1 = new Cola();
//Helper.Llenar(cola1, 1);

//Helper.Informar(pila1,1);
//Helper.Informar(cola1,1 );
//Console.WriteLine("...................EJERCICIO 9.........................");
//Pila pila2 = new Pila();
//Cola cola2 = new Cola();
//ColeccionMultiple coleccion= new ColeccionMultiple(pila2, cola2);

//Helper.Llenar(cola2, 1);
//Helper.Llenar(pila2, 1);

//Helper.Informar(cola2,1);
//Helper.Informar(pila2,1);
//Helper.Informar(coleccion,1);

//Console.WriteLine(".........Prueba de EJERCICIO 11 ...........");
//Persona p1 = new Persona("juan", 123);
//Persona p2 = new Persona("LOLA", 12);
//Console.WriteLine(p1.SosMenor(p2));
//Console.WriteLine(p1.SosMayor(p2));
//Console.WriteLine(p1.SosIgual(p2));

//Console.WriteLine("...................EJERCICIO 14.........................");
//Pila nuevaPila= new Pila();
//Helper.Llenar(nuevaPila,2);
//Helper.Informar(nuevaPila,2);

//Console.WriteLine(".........Prueba de EJERCICIO 15...........");
//Alumno a1 = new Alumno("Juan", 45123654,1047,10);
//Alumno a2 = new Alumno("lisa", 45002123, 1000, 10);
//Console.WriteLine(a1.SosMenor(a2));
//Console.WriteLine(a1.SosMayor(a2));
//Console.WriteLine(a1.SosIgual(a2));


//Console.WriteLine("...................EJERCICIO 2.........................");

//Pila nuevaPila2 = new Pila();
//StrategyComparacion st = new EstrategiaPorPromedio();
//Helper.LlenarAlumnosStrategy(nuevaPila2, st);
//Helper.Informar(nuevaPila2,2);

//Console.WriteLine("...................EJERCICIO 6.P2.........................");
////Utilizamos las colecciones de los ejericicios anteriores para usar iterator
//Conjunto nC= new Conjunto();
//nC.Agregar(new Numero (5));
//nC.Agregar(new Numero (8));
//nC.Agregar(new Numero (15));
//nC.Agregar(new Numero (50));
//nC.Agregar(new Numero (5));
//nC.Agregar(new Numero (5));
//nC.Agregar(new Numero (3));

//ClienteIterator nuevoIterador = new ClienteIterator();

//Console.WriteLine("Recorriendo Pila");
//nuevoIterador.ImprimirColeccion(nuevaPila);

//Console.WriteLine("Recorriendo Cola");
//nuevoIterador.ImprimirColeccion(cola2);

//Console.WriteLine("Recorriendo Conjunto");

//nuevoIterador.ImprimirColeccion(nC);

//Console.WriteLine("...................EJERCICIO 7.P2.........................");
//Pila pila10 = new Pila();
//Cola cola10 = new Cola();
//Conjunto conjunto = new Conjunto();
//Helper.Llenar(pila10,2);
//Helper.Llenar(cola10,2);
//Helper.Llenar(conjunto,2);
//ClienteIterator iterador2 = new ClienteIterator();
//Console.WriteLine("Recorriendo Pila");
//iterador2.ImprimirColeccion(pila10);
//Console.WriteLine("Recorriendo Cola");
//iterador2.ImprimirColeccion(cola10);
//Console.WriteLine("Recorriendo Conjunto");
//iterador2.ImprimirColeccion(conjunto);

//Console.WriteLine("...................EJERCICIO 8.P2.........................");
//Cola colaultima=new Cola();
//Helper.Llenar(colaultima,2);
//Console.WriteLine("...................EJERCICIO 9.........................."); //presenta falla en metodo cambiar strategia
//Pila pilaultima1 = new Pila();
//Helper.Llenar(pilaultima1,2);
//Helper.CambiarEstrategia(pilaultima1, new EstrategiaPorDni());
//Helper.Informar(pilaultima1,2);

//Helper.CambiarEstrategia(pilaultima1, new EstrategiaPorLegajo());
//Helper.Informar(pilaultima1,2);

//Helper.CambiarEstrategia(pilaultima1, new EstrategiaPorNombre());
//Helper.Informar(pilaultima1,2);

//Helper.CambiarEstrategia(pilaultima1, new EstrategiaPorPromedio());
//Helper.Informar(pilaultima1,2);
//Console.WriteLine("...................EJERCICIO 2 P3..........................");
//GeneradorDatosAleatorios nuevo= new GeneradorDatosAleatorios();
//int result= nuevo.NumeroAleatorio(5);
//Console.WriteLine("El numero es: " + result);

//string pal_nueva= nuevo.StringAleatorio(5);
//Console.WriteLine("La palabra es: " + pal_nueva);

//Console.WriteLine("...................EJERCICIO 3 P3..........................");
//LeerDatos Lectura= new LeerDatos();
//Lectura.stringPorTeclado(pal_nueva);
//Lectura.numeroPorTeclado(result);

//Console.WriteLine("....................Implementacion EJE5.....................");
////// Usando la fábrica de números
////PracticasMet.IComparable numAleatorio = FabricaDeComparables.CrearAleatorio(new FabricaNumeros());
////Console.WriteLine("Número aleatorio: " + numAleatorio);

////PracticasMet.IComparable numPorTeclado = FabricaDeComparables.CrearPorTeclado(new FabricaNumeros());
////Console.WriteLine("Número ingresado: " + numPorTeclado);

////// Usando la fábrica de alumnos
////PracticasMet.IComparable alumnoAleatorio = FabricaDeComparables.CrearAleatorio(new FabricaAlumnos());
////Console.WriteLine("Alumno aleatorio: " + alumnoAleatorio);

////PracticasMet.IComparable alumnoPorTeclado = FabricaDeComparables.CrearPorTeclado(new FabricaAlumnos());
////Console.WriteLine("Alumno ingresado: " + alumnoPorTeclado);


//Console.WriteLine("...................EJERCICIO 6.P3.........................");

////// Coleccionable para números
////Icoleccionable coleccionNumeros = new Cola();
////Utilidades.Llenar(coleccionNumeros, new FabricaNumeros());
////Utilidades.Informar(coleccionNumeros, new FabricaNumeros());

////// Coleccionable para alumnos
////Icoleccionable coleccionAlumnos = new Pila();
////Utilidades.Llenar(coleccionAlumnos, new FabricaAlumnos());
////Utilidades.Informar(coleccionAlumnos, new FabricaAlumnos());

//Console.WriteLine("...................EJERCICIO 9.P3.........................");
//// Crear profesor aleatorio
//PracticasMet.IComparable profe1 = FabricaDeComparables.CrearAleatorio(FabricaDeComparables.Opcion.profesor);
//PracticasMet.IComparable profe2 = FabricaDeComparables.CrearAleatorio(FabricaDeComparables.Opcion.profesor);
////Imprimiendo
//Console.WriteLine(profe1);
//Console.WriteLine(profe2);
////comparando
//Console.WriteLine("Profe 1 es menor que profe 2: " +  profe1.SosMenor(profe2));
//Console.WriteLine("Profe 1 es mayor que profe 2: " + profe1.SosMayor(profe2));
//Console.WriteLine("Profe 1 es igual que profe 2: " + profe1.SosIgual(profe2));

//Console.WriteLine("...................EJERCICIO 12.P3.........................");
//Profesor profe3 = new Profesor("Juan", 45102147, 5);
//Alumno alum1 = new Alumno("Sol", 45123321,784521,10);
//Alumno alum2 = new Alumno("Juan", 45123001,784001,7);
//profe3.AgregarObservador(alum1);
//profe3.AgregarObservador(alum2);
//profe3.CambiandoAccion(2);

//Console.WriteLine("...................EJERCICIO 14.P3.........................");
//Profesor profe4 = new Profesor("Juan", 45102147, 5);

//FabricaAlumnos alumnosClase;
//for (int i = 0; i < 20; i++)
//    profe4.AgregarObservador(FabricaDeComparables.CrearAleatorio(FabricaDeComparables.Opcion.alumno));
//Utilidades.DictadoClases(profe4);

//Console.WriteLine("...................EJERCICIO 3.P4........................");
Teacher teacher = new Teacher();

for (int i = 0; i < 20; i++)
{
    //Implementacion Proxy, Decorator y Adapter

    //IAlumno nuevoAlumno = (IAlumno)FabricaDeComparables.CrearAleatorio(FabricaDeComparables.Opcion.alumnosProxy); //Crea un alumno proxy
    //nuevoAlumno = new DecoradorAprobado(nuevoAlumno);       //Implementa el decorator

    //Student adaptado = new AlumnoToStudent(nuevoAlumno);    //Añade el adaptador
    //teacher.goToClass(adaptado);                            //Inicia la clase


    IAlumno nuevoAlumno = (IAlumno)FabricaDeComparables.CrearAleatorio(FabricaDeComparables.Opcion.alumnosMuyEstudiososProxy); //Crea un alumno proxy muy estudioso                                                  
    nuevoAlumno = new DecoradorMultiple(nuevoAlumno, i);    //Prueba Decorator punto 7

    Student adaptado = new AlumnoToStudent(nuevoAlumno);            //Añade el adaptador
    teacher.goToClass(adaptado);                            //Inicia la clase
}
teacher.teachingAClass();
//Console.WriteLine("...................EJERCICIO 6.P4........................");
//IAlumno alumn = (IAlumno)FabricaDeComparables.CrearAleatorio(FabricaDeComparables.Opcion.alumnomuyestudioso );
////Primer decorator
//alumn = new DecoradorLegajo(alumn);
//Console.WriteLine(alumn.MostrarCalificacion());
////Segundo decorator
//alumn = new DecoradorNotaLetra(alumn);
//Console.WriteLine(alumn.MostrarCalificacion());
////tercer decorador
//alumn = new DecoradorAprobado(alumn);
//Console.WriteLine(alumn.MostrarCalificacion());
////cuarto decorador
//alumn = new DecoradorAsteriscos(alumn);
//Console.WriteLine(alumn.MostrarCalificacion());

//Console.WriteLine("...................EJERCICIO 10.P5........................");
//Pila pilaOrdenable = new Pila();
//Aula aula = new Aula();

//pilaOrdenable.SetOrdenInicio(new OrdenInicio(aula));
//pilaOrdenable.SetOrdenLlegaAlumno(new OrdenLlegaAlumno(aula));
//pilaOrdenable.SetOrdenAulaLlena(new OrdenAulaLlena(aula));


//Utilidades.Llenar(pilaOrdenable, FabricaDeComparables.Opcion.alumno );
//Utilidades.Llenar(pilaOrdenable, FabricaDeComparables.Opcion.alumnomuyestudioso);

//Console.WriteLine("...................EJERCICIO 2.P6........................");
Teacher teacher1 = new Teacher();
//Crear el alumno compuesto usando la fábrica
IComparable grupoCompuesto = FabricaDeComparables.CrearAleatorio(FabricaDeComparables.Opcion.alumnosCompuestos);

// Adaptar el grupo para que el Teacher lo pueda usar
Student grupoAdaptado = new AlumnoToStudent((IAlumno)grupoCompuesto);

teacher1.goToClass(grupoAdaptado);              //Inicia la clase

teacher1.teachingAClass();
//// Mostrar detalles individuales del grupo
//((AlumnoCompuesto)grupoCompuesto).MostrarGrupo();

Console.WriteLine("...................EJERCICIO 5.P6........................");
//Duelo de Pares
//Persona jugador1 = new Persona("Gladis", 12345678);
//Persona jugador2 = new Persona("Luis", 87654321);

//JuegoDeCartas juego = new JuegoDueloDePares();
//Persona ganador = juego.Jugar(jugador1, jugador2);

//if (ganador != null)
//    Console.WriteLine($"\n Ganador del juego: {ganador.getNombre}");
//else
//    Console.WriteLine("\n No hubo ganador.");
//...................................................................................................
//Jugo Batalla por rondas

//Persona jugador3 = new Persona("Samanta", 12345678);
//Persona jugador4 = new Persona("Juan", 87654321);

//JuegoDeCartas juego2 = new JuegoBatallaPorRondas();
//Persona ganador2 = juego2.Jugar(jugador3, jugador4);

//if (ganador != null)
//    Console.WriteLine($"\n Ganador del juego: {ganador2.getNombre}");
//else
//    Console.WriteLine("\n No hubo ganador.");

Console.WriteLine("...................EJERCICIO 6.P6........................");

Persona jugador1 = new Persona("Magali", 12345678);
Persona jugador2 = new Persona("Luis", 87654321);

Console.WriteLine("=== Juego: Batalla por Rondas ===");
JuegoDeCartas juego1 = new JuegoBatallaPorRondas();
Persona ganador1 = juego1.Jugar(jugador1, jugador2, 3); // Gana quien llegue a 3 rondas
Console.WriteLine(ganador1 != null ? $"\n Ganador: {ganador1.getNombre}" : "\n No hubo ganador.");

Console.WriteLine("\n=== Juego: Duelo pares ===");
JuegoDeCartas juego2 = new JuegoDueloDePares();
Persona ganador2 = juego2.Jugar(jugador1, jugador2, 10); // Gana quien llegue a 50 puntos acumulados
Console.WriteLine(ganador2 != null ? $"\n Ganador: {ganador2.getNombre}" : "\n No hubo ganador.");

Console.WriteLine("...................EJERCICIO 1.P7........................");

ManejadorDatos manejador = LeerDatos.GetInstance(null);
manejador = GeneradorDatosAleatorios.GetInstance(manejador);

manejador.stringPorTeclado();

Console.WriteLine("...................EJERCICIO 2.P7........................");

IComparable alumnoCreado =   FabricaDeComparables.CrearAleatorio(FabricaDeComparables.Opcion.alumno) ;
Console.WriteLine("Alumno creado: " + alumnoCreado);






