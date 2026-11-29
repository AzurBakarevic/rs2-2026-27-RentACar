import 'package:json_annotation/json_annotation.dart';

import 'reservation.dart';

part 'payment_transaction.g.dart';

@JsonSerializable(createToJson: false)
class PaymentTransaction {
  final int paymentId;
  final PaymentStatus status;
  final double amount;
  final DateTime transactionAt;
  final int reservationId;
  final DateTime pickupAt;
  final DateTime returnAt;
  final int vehicleId;
  final String vehicleName;
  final bool vehicleHasImage;

  PaymentTransaction({
    required this.paymentId,
    required this.status,
    required this.amount,
    required this.transactionAt,
    required this.reservationId,
    required this.pickupAt,
    required this.returnAt,
    required this.vehicleId,
    required this.vehicleName,
    required this.vehicleHasImage,
  });

  bool get isRefund => status == PaymentStatus.refunded;

  factory PaymentTransaction.fromJson(Map<String, dynamic> json) => _$PaymentTransactionFromJson(json);
}
