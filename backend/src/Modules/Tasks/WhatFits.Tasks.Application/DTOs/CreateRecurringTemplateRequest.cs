﻿using WhatFits.Tasks.Domain.Enums;

namespace WhatFits.Tasks.Application.DTOs;

public record CreateRecurringTaskTemplateRequest(
    string Title,
    double Duration = 30,
    List<string>? Tags = null,
    RecurrenceType RecurrenceType = RecurrenceType.Weekly);
