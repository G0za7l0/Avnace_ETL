import 'package:flutter/material.dart';
import 'package:proyectomovil/views/login_view.dart';
import 'models/type_registry.dart'; // Importación necesaria para el FIX
import 'views/catalogos_view.dart';
import 'views/compras_view.dart';
import 'views/home_view.dart';
import 'views/ventas_view.dart';
import 'views/perfil_view.dart';

void main() {
  // --- FIX CRÍTICO: Ejecutar el registro de modelos ---
  registerModels();
  runApp(const MyApp());
}

class MyApp extends StatelessWidget {
  const MyApp({Key? key}) : super(key: key);

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      debugShowCheckedModeBanner: false,
      title: "CellShop App",
      theme: ThemeData(
        primarySwatch: Colors.blue,
        scaffoldBackgroundColor: const Color(0xFFFDFDFD),
      ),
      // Puedes usar MainNavigation o LoginView como home
      home: const LoginView(), 
      // Definición de rutas nombradas (mejor práctica que usar pushReplacement en MainLayout)
      routes: {
        '/catalogos': (context) => const CatalogosView(),
        '/compras': (context) => const ComprasView(),
        '/home': (context) => const HomeView(),
        '/ventas': (context) => const VentasView(),
        '/perfil': (context) => const PerfilView(),
      }
    );
  }
}


