import 'package:flutter/material.dart';
import 'package:proyectomovil/layout/main_layout.dart';

class VentasView extends StatelessWidget {
  const VentasView({Key? key}) : super(key: key);

  @override
  Widget build(BuildContext context) {
    return const MainLayout(
      currentIndex: 3,
      body: Center(child: Text("Gestión de ventas")),
    );
  }
}

