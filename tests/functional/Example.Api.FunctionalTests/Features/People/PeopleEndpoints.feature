Feature: People endpoints
  As an API consumer
  I want to manage people
  So that I can query and maintain records

  Scenario: Scroll returns results and a token
    When I request the first scroll page with page size 5
    Then the response status code should be 200
    And the response should include a scroll token header
    And the response should include people results

  Scenario: Paging returns results and link headers
    When I request page 1 with page size 5
    Then the response status code should be 200
    And the response should include paging link headers
    And the response should include people results

  Scenario: Get by id returns a person
    Given an existing person is available
    When I request the person by id
    Then the response status code should be 200

  Scenario: Get by government id returns a person
    Given an existing person is available
    When I request the person by government id
    Then the response status code should be 200

  Scenario: Create returns created
    When I create a person named "Ada" "Lovelace" with a unique government id
    Then the response status code should be 201
    And the response should include a location header

  Scenario: Update returns no content
    Given a person exists for update
    When I update the person with new details
    Then the response status code should be 204

  Scenario: Delete removes a person
    Given a person exists for deletion
    When I delete the person
    Then the response status code should be 204
    And the deleted person cannot be retrieved
