import 'package:flutter/material.dart';
import '../widgets/custom_bottom_nav.dart';

// Esta clase se puede simplificar, ya que MainNavigation en main.dart maneja la lógica de la barra.
// Sin embargo, si quieres mantenerla para envolver una pantalla, así se ve:
class MainLayout extends StatefulWidget {
  final Widget body;
  final int currentIndex;

  const MainLayout({
    Key? key,
    required this.body,
    required this.currentIndex,
  }) : super(key: key);

  @override
  State<MainLayout> createState() => _MainLayoutState();
}

class _MainLayoutState extends State<MainLayout> {
  void _onTap(int index) {
    // Uso de rutas nombradas definidas en main.dart
    String route = '';
    switch (index) {
      case 0: route = '/catalogos'; break;
      case 1: route = '/compras'; break;
      case 2: route = '/home'; break;
      case 3: route = '/ventas'; break;
      case 4: route = '/perfil'; break;
    }
    // Usar pushReplacementNamed en lugar de pushReplacement para la navegación principal
    Navigator.pushReplacementNamed(context, route); 
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: widget.body,
      bottomNavigationBar: CustomBottomNav(
        currentIndex: widget.currentIndex,
        onTap: _onTap,
      ),
    );
  }
}