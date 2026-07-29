import 'package:flutter/material.dart';
import '../../../categories/data/category_model.dart';

/// Category grid, shared by the full-page manual category step and the modal
/// [CategoryPickerSheet] used from the extraction review screen.
class CategoryGrid extends StatelessWidget {
  final List<CategoryModel> categories;
  final String selected;
  final ValueChanged<String> onSelected;

  const CategoryGrid({
    super.key,
    required this.categories,
    required this.selected,
    required this.onSelected,
  });

  @override
  Widget build(BuildContext context) {
    return GridView.builder(
      shrinkWrap: true,
      physics: const NeverScrollableScrollPhysics(),
      gridDelegate: const SliverGridDelegateWithFixedCrossAxisCount(
        crossAxisCount: 2,
        crossAxisSpacing: 16,
        mainAxisSpacing: 16,
        childAspectRatio: 1,
      ),
      itemCount: categories.length,
      itemBuilder: (context, index) {
        final category = categories[index];
        final isSelected = selected == category.name;

        return GestureDetector(
          onTap: () => onSelected(category.name),
          child: Card(
            color: isSelected
                ? Theme.of(context).colorScheme.primary.withValues(alpha: 0.1)
                : Colors.white,
            shape: RoundedRectangleBorder(
              borderRadius: BorderRadius.circular(16),
              side: isSelected
                  ? BorderSide(color: Theme.of(context).colorScheme.primary, width: 2)
                  : BorderSide.none,
            ),
            child: Column(
              mainAxisAlignment: MainAxisAlignment.center,
              children: [
                Icon(
                  category.iconData,
                  size: 48,
                  color: isSelected ? Theme.of(context).colorScheme.primary : Colors.grey[600],
                ),
                const SizedBox(height: 12),
                Text(
                  category.label.isEmpty
                      ? category.label
                      : '${category.label[0].toUpperCase()}${category.label.substring(1).toLowerCase()}',
                  textAlign: TextAlign.center,
                  style: Theme.of(context).textTheme.bodyMedium?.copyWith(
                        fontWeight: FontWeight.w600,
                        color: isSelected ? Theme.of(context).colorScheme.primary : Colors.grey[800],
                      ),
                ),
              ],
            ),
          ),
        );
      },
    );
  }
}

/// Modal bottom sheet wrapping [CategoryGrid], used from the extraction review
/// screen so changing the suggested category never leaves that screen.
class CategoryPickerSheet extends StatelessWidget {
  final List<CategoryModel> categories;
  final String selected;

  const CategoryPickerSheet({super.key, required this.categories, required this.selected});

  static Future<String?> show(
    BuildContext context, {
    required List<CategoryModel> categories,
    required String selected,
  }) {
    return showModalBottomSheet<String>(
      context: context,
      isScrollControlled: true,
      shape: const RoundedRectangleBorder(
        borderRadius: BorderRadius.vertical(top: Radius.circular(20)),
      ),
      builder: (_) => CategoryPickerSheet(categories: categories, selected: selected),
    );
  }

  @override
  Widget build(BuildContext context) {
    return SafeArea(
      child: Padding(
        padding: EdgeInsets.only(
          left: 24,
          right: 24,
          top: 24,
          bottom: MediaQuery.of(context).viewInsets.bottom + 24,
        ),
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Text('Selecciona una categoría', style: Theme.of(context).textTheme.titleMedium),
            const SizedBox(height: 16),
            ConstrainedBox(
              constraints: BoxConstraints(maxHeight: MediaQuery.of(context).size.height * 0.5),
              child: SingleChildScrollView(
                child: CategoryGrid(
                  categories: categories,
                  selected: selected,
                  onSelected: (name) => Navigator.of(context).pop(name),
                ),
              ),
            ),
          ],
        ),
      ),
    );
  }
}
