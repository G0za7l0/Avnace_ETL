import 'package:flutter/material.dart';
import '../models/compra.dart';
import '../services/api_services.dart';

class CompraController extends ChangeNotifier {
  final ApiServices _api = ApiServices();

  List<Compra> compras = [];
  bool loading = false;
  String? error;

  /// Cargar todas las compras
  Future<void> loadCompras() async {
    loading = true;
    notifyListeners();
    try {
      compras = await _api.getList<Compra>(model: Compra.empty());
      compras = compras.reversed.toList(); // Mostrar como pila
    } catch (e) {
      error = e.toString();
      compras = [];
    } finally {
      loading = false;
      notifyListeners();
    }
  }

  /// Obtener compra por ID
  Future<Compra> obtenerCompraPorId(int id) async {
    loading = true;
    notifyListeners();
    try {
      final compra = await _api.get<Compra>(model: Compra.empty(), id: id.toString());
      return compra;
    } catch (e) {
      error = e.toString();
      rethrow;
    } finally {
      loading = false;
      notifyListeners();
    }
  }

  /// Agregar nueva compra (envía JSON)
  Future<void> addCompra(Compra compra) async {
    loading = true;
    notifyListeners();
    try {
      // Enviar directamente como JSON
      await _api.post<Compra>(model: compra);

      // Recargar lista después de agregar
      await loadCompras();
    } catch (e) {
      error = e.toString();
      rethrow;
    } finally {
      loading = false;
      notifyListeners();
    }
  }

  /// Eliminar compra
  Future<void> eliminarCompra(int id) async {
    loading = true;
    notifyListeners();
    try {
      await _api.delete(model: Compra.empty(), id: id.toString());
      await loadCompras();
    } catch (e) {
      error = e.toString();
      rethrow;
    } finally {
      loading = false;
      notifyListeners();
    }
  }
}

