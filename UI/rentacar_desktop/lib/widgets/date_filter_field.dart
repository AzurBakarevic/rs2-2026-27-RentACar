import 'package:material_ui/material_ui.dart';

import '../utils/app_theme.dart';
import '../utils/formatters.dart';

class DateFilterField extends StatelessWidget {
  const DateFilterField({
    super.key,
    required this.value,
    required this.onChanged,
    this.hintText = 'Datum',
    this.firstDate,
    this.lastDate,
  });

  final DateTime? value;
  final ValueChanged<DateTime?> onChanged;
  final String hintText;
  final DateTime? firstDate;
  final DateTime? lastDate;

  @override
  Widget build(BuildContext context) {
    return SizedBox(
      width: 220,
      child: InkWell(
        borderRadius: BorderRadius.circular(8),
        onTap: () => _pick(context),
        child: InputDecorator(
          isEmpty: value == null,
          decoration: InputDecoration(
            hintText: hintText,
            isDense: true,
            contentPadding: const EdgeInsets.fromLTRB(16, 14, 8, 14),
            suffixIcon: value == null
                ? const Icon(Icons.calendar_today_outlined, color: AppColors.textMuted)
                : IconButton(
                    tooltip: 'Ukloni datum',
                    icon: const Icon(Icons.close),
                    onPressed: () => onChanged(null),
                  ),
          ),
          child: Text(value == null ? '' : formatDate(value!), style: const TextStyle(fontSize: 16)),
        ),
      ),
    );
  }

  Future<void> _pick(BuildContext context) async {
    final now = DateTime.now();
    final first = firstDate ?? DateTime(now.year - 10);
    final last = lastDate ?? DateTime(now.year + 5, 12, 31);
    var initial = value ?? DateTime(now.year, now.month, now.day);
    if (initial.isBefore(first)) {
      initial = first;
    } else if (initial.isAfter(last)) {
      initial = last;
    }
    final picked = await showDatePicker(
      context: context,
      initialDate: initial,
      firstDate: first,
      lastDate: last,
    );
    if (picked != null) {
      onChanged(picked);
    }
  }
}
