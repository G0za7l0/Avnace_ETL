import 'domain_model.dart';

class DetalleCompra {
  final int idDetalleProducto;
  final double precioCompra;
  final int cantidad;
  final double subtotal;
  final bool estado;
  final String? productoNombre;

  DetalleCompra({
    required this.idDetalleProducto,
    required this.precioCompra,
    required this.cantidad,
    double? subtotal,
    this.estado = true,
    this.productoNombre,
  }) : subtotal = subtotal ?? precioCompra * cantidad;

  factory DetalleCompra.fromJson(Map<String, dynamic> json) {
    return DetalleCompra(
      idDetalleProducto: json['id_DetalleProducto'] ?? 0,
      precioCompra: (json['precioCompra'] ?? 0).toDouble(),
      cantidad: json['cantidad'] ?? 0,
      subtotal: (json['subtotal'] ?? (json['precioCompra'] ?? 0) * (json['cantidad'] ?? 0)).toDouble(),
      estado: json['estado'] == 1 || json['estado'] == true,
      productoNombre: json['productoNombre'] ?? json['Producto'],
    );
  }

  Map<String, dynamic> toJson() => {
        'id_DetalleProducto': idDetalleProducto,
        'precioCompra': precioCompra,
        'cantidad': cantidad,
        'subtotal': subtotal,
        'estado': estado,
        'productoNombre': productoNombre,
      };
}

class Compra extends DomainModel {
  final int idCompra;
  final int idProveedor;
  final int idEmpleado;
  final String? proveedorNombre;
  final String? empleadoNombre;
  final double montoTotal;
  final DateTime fechaCompra;
  final bool estado;
  final List<DetalleCompra> detalles;

  Compra({
    required this.idCompra,
    required this.idProveedor,
    required this.idEmpleado,
    this.proveedorNombre,
    this.empleadoNombre,
    required this.montoTotal,
    required this.fechaCompra,
    this.estado = true,
    required this.detalles,
  });

  factory Compra.empty() => Compra(
        idCompra: 0,
        idProveedor: 0,
        idEmpleado: 0,
        proveedorNombre: null,
        empleadoNombre: null,
        montoTotal: 0.0,
        fechaCompra: DateTime.now(),
        estado: true,
        detalles: [],
      );

  factory Compra.fromJson(Map<String, dynamic> json) {
    var detallesJson = json['detalles'] as List? ?? [];
    return Compra(
      idCompra: json['id_Compra'] ?? 0,
      idProveedor: json['id_Proveedor'] ?? 0,
      idEmpleado: json['id_Empleado'] ?? 0,
      proveedorNombre: json['proveedorNombre'] ?? json['Proveedor'],
      empleadoNombre: json['empleadoNombre'] ?? json['Empleado'],
      montoTotal: (json['montoTotal'] ?? 0).toDouble(),
      fechaCompra: DateTime.tryParse(json['fechaCompra'] ?? '') ?? DateTime.now(),
      estado: json['estado'] == 1 || json['estado'] == true,
      detalles: detallesJson.map((e) => DetalleCompra.fromJson(e)).toList(),
    );
  }

  @override
  Map<String, dynamic> toJson() => {
        'id_Compra': idCompra,
        'id_Proveedor': idProveedor,
        'id_Empleado': idEmpleado,
        'proveedorNombre': proveedorNombre,
        'empleadoNombre': empleadoNombre,
        'montoTotal': montoTotal,
        'fechaCompra': fechaCompra.toIso8601String(),
        'estado': estado,
        'detalles': detalles.map((d) => d.toJson()).toList(),
      };

  @override
  String getDomain() => 'Compra';
}

