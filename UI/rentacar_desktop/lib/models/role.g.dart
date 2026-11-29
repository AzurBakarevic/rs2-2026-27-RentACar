// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'role.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Role _$RoleFromJson(Map<String, dynamic> json) => Role(
  id: (json['id'] as num).toInt(),
  name: json['name'] as String,
  editBlockedReason: json['editBlockedReason'] as String?,
  deleteBlockedReason: json['deleteBlockedReason'] as String?,
);

Map<String, dynamic> _$RoleToJson(Role instance) => <String, dynamic>{
  'id': instance.id,
  'name': instance.name,
  'editBlockedReason': instance.editBlockedReason,
  'deleteBlockedReason': instance.deleteBlockedReason,
};
