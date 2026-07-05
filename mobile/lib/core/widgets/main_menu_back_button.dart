import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

/// Back button used on top-level feature pages reached from the field menu.
///
/// Those pages are navigated to via `context.goNamed(...)`, which replaces
/// the navigation stack instead of pushing onto it, so no back arrow is
/// generated automatically. This restores a way back to the main menu.
class MainMenuBackButton extends StatelessWidget {
  const MainMenuBackButton({super.key});

  @override
  Widget build(BuildContext context) {
    return IconButton(
      icon: const Icon(Icons.arrow_back),
      tooltip: 'Volver al menú',
      onPressed: () {
        if (context.canPop()) {
          context.pop();
        } else {
          context.goNamed('field-menu');
        }
      },
    );
  }
}
