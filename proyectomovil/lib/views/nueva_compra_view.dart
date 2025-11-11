import 'package:flutter/material.dart';
import '../controllers/compra_controller.dart';
import '../models/compra.dart';

class NuevaCompraView extends StatefulWidget {
  const NuevaCompraView({super.key});

  @override
  State<NuevaCompraView> createState() => _NuevaCompraViewState();
}

class _NuevaCompraViewState extends State<NuevaCompraView> {
  final CompraController controller = CompraController();

  final _formKey = GlobalKey<FormState>();
  int? selectedProveedor;
  int? selectedEmpleado;
  List<DetalleCompra> detalles = [];
  DateTime fechaCompra = DateTime.now();

  Future<DetalleCompra?> _agregarDetalle() async {
    int? selectedProducto;
    int cantidad = 1;
    double precio = 0.0;

    DetalleCompra? detalle;

    await showModalBottomSheet(
      context: context,
      isScrollControlled: true,
      builder: (context) => StatefulBuilder(
        builder: (context, setStateModal) => Padding(
          padding: EdgeInsets.only(
            bottom: MediaQuery.of(context).viewInsets.bottom,
            left: 16,
            right: 16,
            top: 16,
          ),
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              const Text('Agregar Producto',
                  style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold)),
              TextFormField(
                decoration: const InputDecoration(labelText: 'ID Producto'),
                keyboardType: TextInputType.number,
                onChanged: (v) => selectedProducto = int.tryParse(v),
              ),
              TextFormField(
                decoration: const InputDecoration(labelText: 'Cantidad'),
                keyboardType: TextInputType.number,
                initialValue: '1',
                onChanged: (v) => cantidad = int.tryParse(v) ?? 1,
              ),
              TextFormField(
                decoration: const InputDecoration(labelText: 'Precio'),
                keyboardType: TextInputType.number,
                initialValue: '0',
                onChanged: (v) => precio = double.tryParse(v) ?? 0,
              ),
              const SizedBox(height: 16),
              FilledButton(
                onPressed: () {
                  if (selectedProducto != null) {
                    detalle = DetalleCompra(
                      idDetalleProducto: selectedProducto!,
                      cantidad: cantidad,
                      precioCompra: precio,
                      subtotal: precio * cantidad,
                    );
                  }
                  Navigator.pop(context);
                },
                child: const Text('Agregar'),
              ),
            ],
          ),
        ),
      ),
    );

    return detalle;
  }

  void _guardarCompra() async {
    if (!_formKey.currentState!.validate()) return;

    if (selectedProveedor == null || selectedEmpleado == null) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Seleccione proveedor y empleado')),
      );
      return;
    }

    if (detalles.isEmpty) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Agregue al menos un producto')),
      );
      return;
    }

    final total = detalles.fold(0.0, (sum, d) => sum + d.subtotal);

    final compra = Compra(
      idCompra: 0,
      idProveedor: selectedProveedor!,
      idEmpleado: selectedEmpleado!,
      montoTotal: total,
      fechaCompra: fechaCompra,
      detalles: detalles,
    );

    try {
      await controller.addCompra(compra);
      if (context.mounted) Navigator.pop(context); // Regresa a ComprasView
    } catch (e) {
      if (context.mounted) {
        ScaffoldMessenger.of(context)
            .showSnackBar(SnackBar(content: Text('Error al guardar: $e')));
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Nueva Compra'),
      ),
      body: Padding(
        padding: const EdgeInsets.all(16),
        child: Form(
          key: _formKey,
          child: ListView(
            children: [
              TextFormField(
                decoration: const InputDecoration(labelText: 'ID Proveedor'),
                keyboardType: TextInputType.number,
                onChanged: (v) => selectedProveedor = int.tryParse(v),
              ),
              TextFormField(
                decoration: const InputDecoration(labelText: 'ID Empleado'),
                keyboardType: TextInputType.number,
                onChanged: (v) => selectedEmpleado = int.tryParse(v),
              ),
              const SizedBox(height: 16),
              const Text('Detalles', style: TextStyle(fontWeight: FontWeight.bold)),
              ...detalles.map((d) => ListTile(
                    title: Text('Producto ID: ${d.idDetalleProducto}'),
                    subtitle:
                        Text('Cantidad: ${d.cantidad}  •  Precio: \$${d.precioCompra}'),
                    trailing: IconButton(
                      icon: const Icon(Icons.delete, color: Colors.redAccent),
                      onPressed: () => setState(() => detalles.remove(d)),
                    ),
                  )),
              FilledButton.icon(
                onPressed: () async {
                  final d = await _agregarDetalle();
                  if (d != null) setState(() => detalles.add(d));
                },
                icon: const Icon(Icons.add),
                label: const Text('Agregar Producto'),
              ),
              const SizedBox(height: 16),
              FilledButton(
                onPressed: _guardarCompra,
                child: const Text('Guardar Compra'),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
