import 'package:flutter/material.dart';

class SkeletonLoader extends StatefulWidget {
  final double width;
  final double height;
  final BorderRadius borderRadius;

  const SkeletonLoader({
    Key? key,
    this.width = double.infinity,
    this.height = 20,
    BorderRadius? borderRadius,
  })  : borderRadius = borderRadius ?? const BorderRadius.all(Radius.circular(4)),
        super(key: key);

  @override
  State<SkeletonLoader> createState() => _SkeletonLoaderState();
}

class _SkeletonLoaderState extends State<SkeletonLoader>
    with SingleTickerProviderStateMixin {
  late AnimationController _animationController;

  @override
  void initState() {
    super.initState();
    _animationController = AnimationController(
      duration: const Duration(milliseconds: 1000),
      vsync: this,
    )..repeat();
  }

  @override
  void dispose() {
    _animationController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return AnimatedBuilder(
      animation: _animationController,
      builder: (context, child) {
        return Container(
          width: widget.width,
          height: widget.height,
          decoration: BoxDecoration(
            borderRadius: widget.borderRadius,
            gradient: LinearGradient(
              begin: Alignment.centerLeft,
              end: Alignment.centerRight,
              stops: const [0.0, 0.5, 1.0],
              colors: [
                Colors.grey[300]!,
                Colors.grey[200]!,
                Colors.grey[300]!,
              ],
              transform: GradientRotation(_animationController.value * 3.14),
            ),
          ),
        );
      },
    );
  }
}

class ReportCardSkeleton extends StatelessWidget {
  const ReportCardSkeleton({Key? key}) : super(key: key);

  @override
  Widget build(BuildContext context) {
    return Card(
      margin: const EdgeInsets.symmetric(horizontal: 16, vertical: 8),
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            // Header
            Row(
              mainAxisAlignment: MainAxisAlignment.spaceBetween,
              children: [
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      SkeletonLoader(
                        width: 150,
                        height: 16,
                        borderRadius:
                            const BorderRadius.all(Radius.circular(8)),
                      ),
                      const SizedBox(height: 8),
                      SkeletonLoader(
                        width: 100,
                        height: 12,
                        borderRadius:
                            const BorderRadius.all(Radius.circular(6)),
                      ),
                    ],
                  ),
                ),
                SkeletonLoader(
                  width: 80,
                  height: 24,
                  borderRadius: const BorderRadius.all(Radius.circular(12)),
                ),
              ],
            ),
            const SizedBox(height: 16),

            // Amount and count
            Row(
              children: [
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      SkeletonLoader(
                        width: 40,
                        height: 12,
                        borderRadius:
                            const BorderRadius.all(Radius.circular(6)),
                      ),
                      const SizedBox(height: 8),
                      SkeletonLoader(
                        width: 100,
                        height: 16,
                        borderRadius:
                            const BorderRadius.all(Radius.circular(8)),
                      ),
                    ],
                  ),
                ),
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      SkeletonLoader(
                        width: 40,
                        height: 12,
                        borderRadius:
                            const BorderRadius.all(Radius.circular(6)),
                      ),
                      const SizedBox(height: 8),
                      SkeletonLoader(
                        width: 60,
                        height: 16,
                        borderRadius:
                            const BorderRadius.all(Radius.circular(8)),
                      ),
                    ],
                  ),
                ),
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      SkeletonLoader(
                        width: 40,
                        height: 12,
                        borderRadius:
                            const BorderRadius.all(Radius.circular(6)),
                      ),
                      const SizedBox(height: 8),
                      SkeletonLoader(
                        width: 80,
                        height: 12,
                        borderRadius:
                            const BorderRadius.all(Radius.circular(6)),
                      ),
                    ],
                  ),
                ),
              ],
            ),
          ],
        ),
      ),
    );
  }
}
