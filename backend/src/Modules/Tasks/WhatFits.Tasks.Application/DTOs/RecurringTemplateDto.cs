﻿using WhatFits.Tasks.Domain.Enums;

namespace WhatFits.Tasks.Application.DTOs;

public record RecurringTaskTemplateDto(
    Guid Id,
    string Title,
    double Duration,
    List<string> Tags,
    RecurrenceType RecurrenceType,
    bool IsActive,
    DateTimeOffset CreatedAt);
