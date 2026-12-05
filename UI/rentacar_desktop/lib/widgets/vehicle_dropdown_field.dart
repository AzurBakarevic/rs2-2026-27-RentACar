import 'package:flutter_form_builder/flutter_form_builder.dart';
import 'package:material_ui/material_ui.dart';

import '../models/vehicle.dart';
import '../providers/vehicle_provider.dart';
import '../utils/api_client_exception.dart';
import '../utils/form_validators.dart';

String vehicleLabel(Vehicle vehicle) => '${vehicle.name} (${vehicle.registrationNumber})';

class VehicleDropdownField extends StatelessWidget {
  const VehicleDropdownField({super.key, required this.name, required this.provider});

  final String name;
  final VehicleProvider provider;

  @override
  Widget build(BuildContext context) {
    return FormBuilderField<int>(
      name: name,
      validator: requiredValue('Vozilo je obavezno.'),
      builder: (field) => _VehicleDropdown(field: field, provider: provider),
    );
  }
}

class _VehicleDropdown extends StatefulWidget {
  const _VehicleDropdown({required this.field, required this.provider});

  final FormFieldState<int> field;
  final VehicleProvider provider;

  @override
  State<_VehicleDropdown> createState() => _VehicleDropdownState();
}

class _VehicleDropdownState extends State<_VehicleDropdown> {
  static const int _pageSize = 100;

  final TextEditingController _controller = TextEditingController();
  List<Vehicle>? _vehicles;
  Map<int, String> _labels = const {};
  String? _loadError;

  @override
  void initState() {
    super.initState();
    _controller.addListener(_onTextChanged);
    _load();
  }

  @override
  void dispose() {
    _controller.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final field = widget.field as FormBuilderFieldState<FormBuilderField<int>, int>;
    final vehicles = _vehicles;
    if (vehicles == null) {
      return TextField(
        enabled: false,
        decoration: InputDecoration(
          labelText: 'Vozilo',
          hintText: 'Učitavanje vozila…',
          floatingLabelBehavior: FloatingLabelBehavior.always,
          errorText: _loadError ?? field.errorText,
          suffixIcon: _loadError == null
              ? const Icon(Icons.arrow_drop_down)
              : IconButton(tooltip: 'Pokušaj ponovo', onPressed: _load, icon: const Icon(Icons.refresh)),
        ),
      );
    }

    return DropdownMenu<int>(
      controller: _controller,
      focusNode: field.effectiveFocusNode,
      initialSelection: field.value,
      expandedInsets: EdgeInsets.zero,
      menuHeight: 320,
      enableFilter: true,
      label: const Text('Vozilo'),
      hintText: 'Odaberite ili upišite marku, model ili registraciju',
      errorText: field.errorText,
      menuStyle: const MenuStyle(
        backgroundColor: WidgetStatePropertyAll(Colors.white),
        surfaceTintColor: WidgetStatePropertyAll(Colors.transparent),
      ),
      dropdownMenuEntries: [
        for (final vehicle in vehicles) DropdownMenuEntry(value: vehicle.id, label: _labels[vehicle.id]!),
      ],
      onSelected: field.didChange,
    );
  }

  void _onTextChanged() {
    final selectedId = widget.field.value;
    if (selectedId != null && _controller.text != _labels[selectedId]) {
      widget.field.didChange(null);
    }
  }

  Future<void> _load() async {
    setState(() => _loadError = null);
    try {
      final vehicles = <Vehicle>[];
      var page = 1;
      List<Vehicle> items;
      do {
        final result = await widget.provider.get(filter: {'page': page++, 'pageSize': _pageSize});
        items = result.items ?? const [];
        vehicles.addAll(items);
      } while (items.length == _pageSize);

      if (mounted) {
        setState(() {
          _labels = {for (final vehicle in vehicles) vehicle.id: '${vehicle.name} · ${vehicle.registrationNumber}'};
          _vehicles = vehicles;
        });
      }
    } on UnauthorizedException catch (_) {
    } on ApiClientException catch (e) {
      _showLoadError(e.message);
    } catch (e) {
      debugPrint('Učitavanje vozila nije uspjelo: $e');
      _showLoadError('Odgovor servera nije moguće pročitati.');
    }
  }

  void _showLoadError(String message) {
    if (mounted) {
      setState(() => _loadError = message);
    }
  }
}
