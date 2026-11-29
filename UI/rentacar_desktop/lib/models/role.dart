import 'package:json_annotation/json_annotation.dart';

import 'named_entity.dart';

part 'role.g.dart';

@JsonSerializable()
class Role implements NamedEntity {
  @override
  final int id;
  @override
  final String name;
  final String? editBlockedReason;
  @override
  final String? deleteBlockedReason;

  Role({required this.id, required this.name, this.editBlockedReason, this.deleteBlockedReason});

  factory Role.fromJson(Map<String, dynamic> json) => _$RoleFromJson(json);

  Map<String, dynamic> toJson() => _$RoleToJson(this);
}
